public class MockClipboardTests
{
    [Test]
    public void SetTextCanBeOverridden()
    {
        var clipboard = new RecordingClipboard();

        clipboard.SetText("Foo");

        Assert.AreEqual("Foo", clipboard.Text);
    }

    [Test]
    public async Task IsAlwaysEmpty()
    {
        var clipboard = new MockClipboard();

        clipboard.SetText("Foo");
        clipboard.SetImage(ImageTests.Png);
        clipboard.SetFiles(["file"]);
        Assert.IsNull(clipboard.GetText());
        Assert.IsNull(clipboard.GetImage());
        Assert.IsEmpty(clipboard.GetFiles());

        await clipboard.SetTextAsync("Foo");
        await clipboard.SetImageAsync(ImageTests.Png);
        await clipboard.SetFilesAsync(["file"]);
        Assert.IsNull(await clipboard.GetTextAsync());
        Assert.IsNull(await clipboard.GetImageAsync());
        Assert.IsEmpty(await clipboard.GetFilesAsync());
    }

    [Test]
    public async Task DoesNotUseTheSystemClipboard()
    {
        ClipboardService.SetText("Before");
        var clipboard = new MockClipboard();

        clipboard.SetText("Foo");
        await clipboard.SetTextAsync("Foo");

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    class RecordingClipboard :
        MockClipboard
    {
        public string? Text { get; private set; }

        public override void SetText(string text) =>
            Text = text;
    }
}
