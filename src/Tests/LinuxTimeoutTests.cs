#if NET
using System.Runtime.Versioning;

[Platform("Linux")]
[SupportedOSPlatform("linux")]
public class LinuxTimeoutTests
{
    [Test]
    public void SlowReadSucceeds() =>
        WithXsel(
            "sleep 1; echo Foo",
            _ => Assert.AreEqual("Foo\n", ClipboardService.GetText()));

    [Test]
    public void ProcessIsStoppedAfterTimeout() =>
        WithXsel(
            "echo $$ > $0.pid; exec sleep 60",
            xsel =>
            {
                var exception = Assert.Throws<Exception>(() => ClipboardService.GetText())!;
                Assert.That(exception.Message, Does.StartWith("Process timed out."));

                var processId = File.ReadAllText($"{xsel}.pid").Trim();
                Assert.That(() => Directory.Exists($"/proc/{processId}"), Is.False.After(2000, 50));
            });

    // Puts a script named xsel at the start of the PATH
    static void WithXsel(string script, Action<string> action)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        var directory = Directory.CreateTempSubdirectory("TextCopy");
        try
        {
            var xsel = Path.Combine(directory.FullName, "xsel");
            File.WriteAllText(xsel, $"#!/bin/bash\n{script}\n");
            File.SetUnixFileMode(xsel, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            Environment.SetEnvironmentVariable("PATH", $"{directory.FullName}:{path}");

            action(xsel);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", path);
            directory.Delete(true);
        }
    }
}
#endif
