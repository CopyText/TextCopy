public class BlockingTests
{
    // A UI thread that blocks on the task cannot also run the continuation, so the library must not
    // need it to. On Linux every call waits for a process, so without that it always deadlocks.
    [Test]
    public void BlockingOnAsyncDoesNotDeadlock()
    {
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new BlockedContext());
            ClipboardService.SetTextAsync("Foo").GetAwaiter().GetResult();
            ClipboardService.GetTextAsync().GetAwaiter().GetResult();
        })
        {
            IsBackground = true
        };
        thread.Start();

        Assert.IsTrue(thread.Join(TimeSpan.FromSeconds(10)), "Deadlocked");
    }

    class BlockedContext :
        SynchronizationContext
    {
        public override void Post(SendOrPostCallback callback, object? state)
        {
        }
    }
}
