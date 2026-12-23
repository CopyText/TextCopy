[Platform("Win")]
public class WindowsClipboardBusyTests
{
    [Test]
    public async Task SetWaits()
    {
        ClipboardService.SetText("Before");

        await AssertWaits(() => ClipboardService.SetText("After"));

        Assert.AreEqual("After", ClipboardService.GetText());
    }

    [Test]
    public async Task GetWaits()
    {
        ClipboardService.SetText("Foo");

        string? text = null;
        await AssertWaits(() => text = ClipboardService.GetText());

        Assert.AreEqual("Foo", text);
    }

    // WindowsClipboardThreadTests has the async equivalent
    static async Task AssertWaits(Action action)
    {
        Task task;
        using (new BusyClipboard())
        {
            task = Task.Run(action);

            // Enough for a few attempts. The library gives up after about a second.
            await Task.Delay(100);
            Assert.IsFalse(task.IsCompleted);
        }

        await task;
    }

    [Test]
    public void SetGivesUp()
    {
        ClipboardService.SetText("Before");

        using (new BusyClipboard())
        {
            var exception = Assert.Throws<Win32Exception>(() => ClipboardService.SetText("After"))!;
            Assert.AreEqual(accessDenied, exception.NativeErrorCode);
        }

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public async Task SetAsyncGivesUp()
    {
        ClipboardService.SetText("Before");

        using (new BusyClipboard())
        {
            var exception = (await Assert.ThrowsAsync<Win32Exception>(() => ClipboardService.SetTextAsync("After")))!;
            Assert.AreEqual(accessDenied, exception.NativeErrorCode);
        }

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public Task CancelSetText() =>
        AssertCancels(_ => ClipboardService.SetTextAsync("After", _));

    [Test]
    public Task CancelGetText() =>
        AssertCancels(_ => ClipboardService.GetTextAsync(_));

    [Test]
    public Task CancelSetImage() =>
        AssertCancels(_ => ClipboardService.SetImageAsync(ImageTests.Png, _));

    [Test]
    public Task CancelGetImage() =>
        AssertCancels(_ => ClipboardService.GetImageAsync(_));

    [Test]
    public Task CancelSetFiles() =>
        AssertCancels(_ => ClipboardService.SetFilesAsync(["file"], _));

    [Test]
    public Task CancelGetFiles() =>
        AssertCancels(_ => ClipboardService.GetFilesAsync(_));

    // Cancels part way through, while the call is waiting for the clipboard
    static async Task AssertCancels(Func<CancellationToken, Task> action)
    {
        ClipboardService.SetText("Before");

        using (new BusyClipboard())
        {
            using var source = new CancellationTokenSource();
            var task = action(source.Token);
            Assert.IsFalse(task.IsCompleted);

            source.Cancel();

            await Assert.ThrowsAsync<TaskCanceledException>(() => task);
        }

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    const int accessDenied = 5;
}
