using System.Runtime.InteropServices;

static partial class WindowsClipboard
{
    public static async Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation)
    {
        var paths = new List<string>();
        await UseClipboardAsync(() => InnerGetFiles(paths), cancellation);
        return paths;
    }

    public static IReadOnlyList<string> GetFiles()
    {
        var paths = new List<string>();
        UseClipboard(() => InnerGetFiles(paths));
        return paths;
    }

    public static Task SetFilesAsync(List<string> paths, Cancel cancellation)
    {
        var dropFiles = ToDropFiles(paths);
        return UseClipboardAsync(() => InnerSetFiles(dropFiles), cancellation);
    }

    public static void SetFiles(List<string> paths)
    {
        var dropFiles = ToDropFiles(paths);
        UseClipboard(() => InnerSetFiles(dropFiles));
    }

    static void InnerSetFiles(byte[] dropFiles)
    {
        try
        {
            EmptyClipboard();
            SetBytes(cfHDrop, dropFiles);
        }
        finally
        {
            CloseClipboard();
        }
    }

    static void InnerGetFiles(List<string> paths)
    {
        try
        {
            var drop = GetClipboardData(cfHDrop);
            if (drop == default)
            {
                return;
            }

            var count = DragQueryFile(drop, uint.MaxValue, null, 0);
            for (uint index = 0; index < count; index++)
            {
                // The length does not include the null terminator, but the buffer needs room for it
                var length = DragQueryFile(drop, index, null, 0);
                var buffer = new char[length + 1];
                DragQueryFile(drop, index, buffer, (uint) buffer.Length);
                paths.Add(new(buffer, 0, (int) length));
            }
        }
        finally
        {
            CloseClipboard();
        }
    }

    // A DROPFILES header, and then the paths. Each path ends with a null, and so does the list.
    static byte[] ToDropFiles(List<string> paths)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        // Where the paths start
        writer.Write(20);
        // The drop point, which is not used on the clipboard
        writer.Write(0);
        writer.Write(0);
        writer.Write(0);
        // The paths are Unicode
        writer.Write(1);
        writer.Write(Encoding.Unicode.GetBytes(string.Concat(paths.Select(_ => $"{_}\0"))));
        writer.Write((short) 0);
        return stream.ToArray();
    }

    const uint cfHDrop = 15;

    [DllImport("shell32.dll", EntryPoint = "DragQueryFileW", CharSet = CharSet.Unicode)]
    static extern uint DragQueryFile(IntPtr drop, uint index, [Out] char[]? buffer, uint length);
}
