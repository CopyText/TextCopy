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
    }

    // Has the same methods as IJSRuntime
    public class FakeRuntime
    {
        public string? Text { get; private set; }
        public CancellationToken? Token { get; set; }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? arguments)
        {
            if (identifier == "navigator.clipboard.writeText")
            {
                Text = (string?) arguments![0];
                return default;
            }

            Assert.AreEqual("navigator.clipboard.readText", identifier);
            return new((TValue) (object) Text!);
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellation, object?[]? arguments)
        {
            Token = cancellation;
            return InvokeAsync<TValue>(identifier, arguments);
        }
    }
}
#endif
