static partial class LinuxClipboard
{
    const string uriListType = "text/uri-list";

    public static IReadOnlyList<string> GetFiles()
    {
        using var output = new TempFile();
        using var scratch = new TempFile();
        BashRunner.Run(GetFilesCommand(output, scratch));
        return ToPaths(File.ReadAllText(output.Path));
    }

    public static async Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation)
    {
        using var output = new TempFile();
        using var scratch = new TempFile();
        await BashRunner.RunAsync(GetFilesCommand(output, scratch), cancellation);
        return ToPaths(await File.ReadAllTextAsync(output.Path, cancellation));
    }

    public static void SetFiles(List<string> paths)
    {
        using var input = new TempFile();
        using var scratch = new TempFile();
        File.WriteAllText(input.Path, FromPaths(paths));
        BashRunner.Run(SetFilesCommand(input, scratch));
    }

    public static async Task SetFilesAsync(List<string> paths, Cancel cancellation)
    {
        using var input = new TempFile();
        using var scratch = new TempFile();
        await File.WriteAllTextAsync(input.Path, FromPaths(paths), cancellation);
        await BashRunner.RunAsync(SetFilesCommand(input, scratch), cancellation);
    }

    static string GetFilesCommand(TempFile output, TempFile scratch) =>
        isWsl
            ? WslCommands.ReadFiles(output, scratch)
            : XclipCommands.Read(uriListType, output, scratch);

    static string SetFilesCommand(TempFile input, TempFile scratch) =>
        isWsl
            ? WslCommands.WriteFiles(input, scratch)
            : XclipCommands.Write(uriListType, input, scratch);

    static string FromPaths(List<string> paths)
    {
        if (isWsl)
        {
            return string.Concat(paths.Select(_ => $"{_}\0"));
        }

        // https://datatracker.ietf.org/doc/html/rfc2483#section-5
        return string.Concat(paths.Select(_ => $"{ToUri(_)}\r\n"));
    }

    static List<string> ToPaths(string output)
    {
        var lines = output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (isWsl)
        {
            return lines.ToList();
        }

        // The list can also have comments, and links to other places
        return lines
            .Where(_ => _.StartsWith(fileScheme, StringComparison.OrdinalIgnoreCase))
            .Select(ToPath)
            .ToList();
    }

    const string fileScheme = "file://";

    // Not Uri, since a path can contain characters that it treats as a query or a fragment
    static string ToUri(string path) =>
        fileScheme + string.Join("/", path.Split('/').Select(Uri.EscapeDataString));

    static string ToPath(string uri)
    {
        // Some apps include the name of the machine: file://machine/path
        var start = uri.IndexOf('/', fileScheme.Length);
        return start == -1 ? "/" : Uri.UnescapeDataString(uri.Remove(0, start));
    }
}
