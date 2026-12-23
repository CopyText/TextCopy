[TestFixture]
public class ClipboardTests
{
    [Test]
    public async Task Simple()
    {
        VerifyInner("Foo");
        VerifyInner("🅢");
        await VerifyInnerAsync("Foo");
        await VerifyInnerAsync("🅢");
    }

    [Test]
    public async Task RoundTripInstance()
    {
        var clipboard = new Clipboard();

        ClipboardService.SetText("Before");
        clipboard.SetText("Foo");
        Assert.AreEqual("Foo", clipboard.GetText());

        ClipboardService.SetText("Before");
        await clipboard.SetTextAsync("Foo");
        Assert.AreEqual("Foo", await clipboard.GetTextAsync());
    }

    static void VerifyInner(string expected)
    {
        ClipboardService.SetText(expected);

        var actual = new Clipboard().GetText();
        Assert.AreEqual(expected, actual);
    }

    static async Task VerifyInnerAsync(string expected)
    {
        await new Clipboard().SetTextAsync(expected);

        var actual = await ClipboardService.GetTextAsync();
        Assert.AreEqual(expected, actual);
    }
}