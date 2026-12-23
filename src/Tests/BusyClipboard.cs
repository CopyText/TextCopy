// Keeps the clipboard open from another window, as another app can, until it is disposed
class BusyClipboard :
    IDisposable
{
    ManualResetEventSlim release = new();
    Thread thread;

    public BusyClipboard()
    {
        var busy = new ManualResetEventSlim();
        thread = new(() =>
        {
            WindowsClipboardThreadTests.UseClipboardFromWindow(() =>
            {
                busy.Set();
                release.Wait();
            });
        });
        thread.Start();
        Assert.IsTrue(busy.Wait(TimeSpan.FromSeconds(10)), "Another app kept the clipboard open");
    }

    public void Dispose()
    {
        release.Set();
        thread.Join();
    }
}
