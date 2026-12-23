#if NET
public class BlazorClipboardTests
{
    [Test]
    public async Task Simple()
    {
        var runtime = new FakeRuntime();
        var clipboard = new BlazorClipboard(runtime);

        await clipboard.SetTextAsync("Foo");

        Assert.AreEqual("Foo", await clipboard.GetTextAsync());
        Assert.IsNull(runtime.Token);
    }

    [Test]
    public async Task PassesCancellationToken()
    {
        var runtime = new FakeRuntime();
        var clipboard = new BlazorClipboard(runtime);
        using var source = new CancellationTokenSource();

        await clipboard.SetTextAsync("Foo", source.Token);
        Assert.AreEqual(source.Token, runtime.Token);

        runtime.Token = null;
        Assert.AreEqual("Foo", await clipboard.GetTextAsync(source.Token));
        Assert.AreEqual(source.Token, runtime.Token);
    }

    [Test]
    public void SyncIsNotSupported()
    {
        var runtime = new FakeRuntime();
        var clipboard = new BlazorClipboard(runtime);

        Assert.Throws<NotSupportedException>(() => clipboard.SetText("Foo"));
        Assert.Throws<NotSupportedException>(() => clipboard.GetText());
        Assert.IsNull(runtime.Text);

        Assert.Throws<NotSupportedException>(() => clipboard.SetImage(ImageTests.Png));
        Assert.Throws<NotSupportedException>(() => clipboard.GetImage());
        Assert.IsNull(runtime.Image);
    }

    [Test]
    public async Task Image()
    {
        var runtime = new FakeRuntime();
        var clipboard = new BlazorClipboard(runtime);

        Assert.IsNull(await clipboard.GetImageAsync());
        await clipboard.SetImageAsync(ImageTests.Png);

        Assert.AreEqual(ImageTests.Png, await clipboard.GetImageAsync());
        await Assert.ThrowsAsync<ArgumentException>(() => clipboard.SetImageAsync([1, 2, 3]));
    }

    [Test]
    public void FilesAreNotSupported()
    {
        var clipboard = new BlazorClipboard(new FakeRuntime());

        Assert.Throws<NotSupportedException>(() => clipboard.SetFiles(["file"]));
        Assert.Throws<NotSupportedException>(() => clipboard.SetFilesAsync(["file"]));
        Assert.Throws<NotSupportedException>(() => clipboard.GetFiles());
        Assert.Throws<NotSupportedException>(() => clipboard.GetFilesAsync());
    }

    // Has the same methods as IJSRuntime
    public class FakeRuntime
    {
        public string? Text { get; private set; }
        public byte[]? Image { get; private set; }
        public CancellationToken? Token { get; set; }
        bool imported;

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? arguments)
        {
            switch (identifier)
            {
                case "navigator.clipboard.writeText":
                    Text = (string?) arguments![0];
                    return default;
                case "navigator.clipboard.readText":
                    return new((TValue) (object) Text!);
                case "import":
                    Assert.That((string?) arguments![0], Does.StartWith("data:text/javascript,"));
                    imported = true;
                    return default;
                case "textCopy.writeImage":
                    Assert.IsTrue(imported);
                    Image = (byte[]?) arguments![0];
                    return default;
                case "textCopy.readImage":
                    Assert.IsTrue(imported);
                    return new((TValue) (object) Image!);
                default:
                    throw new($"Unexpected identifier: {identifier}");
            }
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellation, object?[]? arguments)
        {
            Token = cancellation;
            return InvokeAsync<TValue>(identifier, arguments);
        }
    }
}
#endif
