[Platform("MacOsX")]
public class OsxClipboardTests
{
    [Test]
    public void RepeatedReadsDoNotLeak()
    {
        // Not ASCII, so that AppKit has to convert it rather than return its own buffer
        ClipboardService.SetText(new('é', 1_000_000));

        // The first reads also allocate memory that is then reused
        Read(10);
        var before = GetMemory();
        Read(200);
        var growth = GetMemory() - before;

        // Each leaked read would be at least 2 MB, so 400 MB in total
        Assert.Less(growth / 1024 / 1024, 100, "MB of growth");
    }

    static void Read(int count)
    {
        for (var i = 0; i < count; i++)
        {
            ClipboardService.GetText();
        }
    }

    static long GetMemory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        using var process = Process.GetCurrentProcess();
        return process.WorkingSet64;
    }
}
