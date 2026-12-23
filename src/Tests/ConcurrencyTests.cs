[Platform("Win")]
public class ConcurrencyTests
{
    // Without exclusive access this corrupts the heap, which ends the process
    [Test]
    public async Task ConcurrentUse()
    {
        ClipboardService.SetText("Foo");

        await Task.WhenAll(
            Repeat(() => ClipboardService.SetText("Foo")),
            Repeat(() => ClipboardService.SetTextAsync("Foo").GetAwaiter().GetResult()),
            Repeat(() => Assert.AreEqual("Foo", ClipboardService.GetText())),
            Repeat(() => Assert.AreEqual("Foo", ClipboardService.GetTextAsync().GetAwaiter().GetResult())));
    }

    static Task Repeat(Action action) =>
        Task.Factory.StartNew(
            () =>
            {
                for (var i = 0; i < 500; i++)
                {
                    action();
                }
            },
            TaskCreationOptions.LongRunning);
}
