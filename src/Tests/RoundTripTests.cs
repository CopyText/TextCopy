// No build agent runs these on WSL, so run them there by hand after changing WslCommands
public class RoundTripTests
{
    [TestCase("Foo")]
    [TestCase("Bush hid the facts")]
    [TestCase("café – 🅢")]
    [TestCase("汉语")]
    [TestCase("  spaces  ")]
    [TestCase("quotes ' \" ` and $variable")]
    [TestCase("line\nfeed\n")]
    [TestCase("carriage\r\nreturn")]
    [TestCase("")]
    public async Task RoundTrip(string text)
    {
        ClipboardService.SetText(text);
        Assert.AreEqual(text, ClipboardService.GetText());

        ClipboardService.SetText("Before");
        await ClipboardService.SetTextAsync(text);
        Assert.AreEqual(text, await ClipboardService.GetTextAsync());
    }
}
