#if NET
[Platform("Linux")]
public class LinuxTempPathTests
{
    [Test]
    public async Task TempPathWithSpaceAndQuote()
    {
        var tempPath = Environment.GetEnvironmentVariable("TMPDIR");
        var directory = Directory.CreateTempSubdirectory("Text Copy's ");
        try
        {
            Environment.SetEnvironmentVariable("TMPDIR", directory.FullName);

            ClipboardService.SetText("Foo");
            Assert.AreEqual("Foo", ClipboardService.GetText());

            await ClipboardService.SetTextAsync("Bar");
            Assert.AreEqual("Bar", await ClipboardService.GetTextAsync());

            Assert.IsEmpty(directory.GetFiles());
        }
        finally
        {
            Environment.SetEnvironmentVariable("TMPDIR", tempPath);
            directory.Delete(true);
        }
    }
}
#endif
