#if NET
[Platform("Linux")]
public class LinuxClipboardTests
{
    [Test]
    public void XselMissing() =>
        WithoutClipboardTools(() =>
        {
            var setException = Assert.Throws<Exception>(() => ClipboardService.SetText("Foo"))!;
            Assert.That(setException.Message, Does.StartWith("xsel was not found."));

            var getException = Assert.Throws<Exception>(() => ClipboardService.GetText())!;
            Assert.That(getException.Message, Does.StartWith("xsel was not found."));
        });

    [Test]
    public void XclipMissing() =>
        WithoutClipboardTools(() =>
        {
            var setException = Assert.Throws<Exception>(() => ClipboardService.SetImage(ImageTests.Png))!;
            Assert.That(setException.Message, Does.StartWith("xclip was not found."));

            var getException = Assert.Throws<Exception>(() => ClipboardService.GetFiles())!;
            Assert.That(getException.Message, Does.StartWith("xclip was not found."));
        });

    static void WithoutClipboardTools(Action action)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        var directory = Directory.CreateTempSubdirectory("TextCopy");
        try
        {
            // A PATH with only these, so xsel and xclip are not found even when they are installed
            foreach (var command in new[] {"bash", "cat", "grep"})
            {
                File.CreateSymbolicLink(Path.Combine(directory.FullName, command), $"/bin/{command}");
            }

            Environment.SetEnvironmentVariable("PATH", directory.FullName);

            action();
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", path);
            directory.Delete(true);
        }
    }
}
#endif
