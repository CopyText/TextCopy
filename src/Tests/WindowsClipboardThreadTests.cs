using System.Runtime.InteropServices;

[Platform("Win")]
public class WindowsClipboardThreadTests
{
    [Test]
    public Task SetClosesTheClipboard() =>
        AssertClosesTheClipboard(() => ClipboardService.SetTextAsync("Foo"));

    [Test]
    public Task GetClosesTheClipboard()
    {
        ClipboardService.SetText("Foo");
        return AssertClosesTheClipboard(() => ClipboardService.GetTextAsync());
    }

    // The clipboard is busy at first, so the call has to wait. The context then resumes it on a new
    // thread each time. That must not leave the clipboard open, since that blocks every other app.
    static async Task AssertClosesTheClipboard(Func<Task> action)
    {
        using var busy = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var other = new Thread(() =>
        {
            UseClipboardFromWindow(() =>
            {
                busy.Set();
                release.Wait();
            });
        });
        other.Start();
        Assert.IsTrue(busy.Wait(TimeSpan.FromSeconds(10)), "Another app kept the clipboard open");

        using var context = new NewThreadContext();
        Task? task = null;
        var caller = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(context);
            task = action();
        });
        caller.Start();
        caller.Join();
        Assert.IsFalse(task!.IsCompleted);

        release.Set();
        other.Join();
        await task;

        var opened = false;
        var next = new Thread(() => opened = UseClipboardFromWindow(() => { }));
        next.Start();
        next.Join();
        Assert.IsTrue(opened, "The clipboard was left open");
    }

    static bool UseClipboardFromWindow(Action action)
    {
        var window = CreateWindowEx(0, "STATIC", null, 0, 0, 0, 0, 0, messageOnly, default, default, default);
        try
        {
            // Another app can have the clipboard open, so keep trying for a while. A clipboard that was
            // left open stays open for longer than this, since its thread is kept alive.
            if (!SpinWait.SpinUntil(() => OpenClipboard(window), TimeSpan.FromSeconds(5)))
            {
                return false;
            }

            action();
            return CloseClipboard();
        }
        finally
        {
            DestroyWindow(window);
        }
    }

    // Windows closes the clipboard when the thread that opened it exits, so the threads are kept
    // alive, as thread pool threads would be.
    class NewThreadContext :
        SynchronizationContext,
        IDisposable
    {
        ManualResetEventSlim finished = new();

        public override void Post(SendOrPostCallback callback, object? state)
        {
            var thread = new Thread(() =>
            {
                callback(state);
                finished.Wait();
            })
            {
                IsBackground = true
            };
            thread.Start();
        }

        public void Dispose() =>
            finished.Set();
    }

    static IntPtr messageOnly = new(-3);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowEx(uint extendedStyle, string className, string? windowName, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool DestroyWindow(IntPtr window);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool OpenClipboard(IntPtr newOwner);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool CloseClipboard();
}
