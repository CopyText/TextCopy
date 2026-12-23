public class ClipboardServiceTests
{
    [Test]
    public async Task Simple()
    {
        // ReSharper disable MethodHasAsyncOverload
        VerifyInner("Foo");
        VerifyInner("🅢");
        // ReSharper restore MethodHasAsyncOverload
        await VerifyInnerAsync("Foo");
        await VerifyInnerAsync("🅢");
    }

    [Test]
    public void NullText()
    {
        ClipboardService.SetText("Before");

        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetText(null!));
        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetTextAsync(null!));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public async Task PassesCancellationToken()
    {
        // A token that is never cancelled must not interfere with normal operation.
        using var source = new CancellationTokenSource();
        var token = source.Token;

        await ClipboardService.SetTextAsync("Foo", token);

        var actual = await ClipboardService.GetTextAsync(token);
        Assert.AreEqual("Foo", actual);
    }

    [Test]
    public async Task AlreadyCancelled()
    {
        ClipboardService.SetText("Before");

        using var source = new CancellationTokenSource();
        source.Cancel();
        var token = source.Token;

        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.SetTextAsync("After", token));
        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.GetTextAsync(token));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    static void VerifyInner(string expected)
    {
        ClipboardService.SetText(expected);

        var actual = ClipboardService.GetText();
        Assert.AreEqual(expected, actual);
    }

    static async Task VerifyInnerAsync(string expected)
    {
        await ClipboardService.SetTextAsync(expected);

        var actual = await ClipboardService.GetTextAsync();
        Assert.AreEqual(expected, actual);
    }
}
