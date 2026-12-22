#if NET
using TextCopy;

[Platform("Linux")]
public class LinuxClipboardTests
{
    [Test]
    public void XselMissing()
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        var directory = Directory.CreateTempSubdirectory("TextCopy");
        try
        {
            // A PATH with only bash and cat, so xsel is not found even when it is installed
            foreach (var command in new[] {"bash", "cat"})
            {
                File.CreateSymbolicLink(Path.Combine(directory.FullName, command), $"/bin/{command}");
            }

            Environment.SetEnvironmentVariable("PATH", directory.FullName);

            var setException = Assert.Throws<Exception>(() => ClipboardService.SetText("Foo"))!;
            Assert.That(setException.Message, Does.StartWith("xsel was not found."));

            var getException = Assert.Throws<Exception>(() => ClipboardService.GetText())!;
            Assert.That(getException.Message, Does.StartWith("xsel was not found."));
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", path);
            directory.Delete(true);
        }
    }
}
#endif
