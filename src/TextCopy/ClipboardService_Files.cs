namespace TextCopy;

public static partial class ClipboardService
{
    /// <summary>
    /// Retrieves the full paths of the files and directories on the Clipboard.
    /// Returns an empty list if the Clipboard does not contain any.
    /// </summary>
    public static Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation = default)
    {
        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled<IReadOnlyList<string>>(cancellation);
        }

        return OnPlatform(
            () => WindowsClipboard.GetFilesAsync(cancellation),
            () => Task.FromResult(OsxClipboard.GetFiles()),
            () => LinuxClipboard.GetFilesAsync(cancellation));
    }

    /// <summary>
    /// Retrieves the full paths of the files and directories on the Clipboard.
    /// Returns an empty list if the Clipboard does not contain any.
    /// </summary>
    public static IReadOnlyList<string> GetFiles() =>
        OnPlatform(
            () => WindowsClipboard.GetFiles(),
            () => OsxClipboard.GetFiles(),
            () => LinuxClipboard.GetFiles());

    /// <summary>
    /// Clears the Clipboard and then adds files to it, as copying them in a file manager does.
    /// </summary>
    /// <param name="paths">The files and directories. Relative paths are resolved using the current directory.</param>
    /// <param name="cancellation">Cancels the operation.</param>
    public static Task SetFilesAsync(IEnumerable<string> paths, Cancel cancellation = default)
    {
        var fullPaths = GetFullPaths(paths);

        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled(cancellation);
        }

        return OnPlatform(
            () => WindowsClipboard.SetFilesAsync(fullPaths, cancellation),
            () =>
            {
                OsxClipboard.SetFiles(fullPaths);
                return Task.CompletedTask;
            },
            () => LinuxClipboard.SetFilesAsync(fullPaths, cancellation));
    }

    /// <summary>
    /// Clears the Clipboard and then adds files to it, as copying them in a file manager does.
    /// </summary>
    /// <param name="paths">The files and directories. Relative paths are resolved using the current directory.</param>
    public static void SetFiles(IEnumerable<string> paths)
    {
        var fullPaths = GetFullPaths(paths);

        OnPlatform(
            () => WindowsClipboard.SetFiles(fullPaths),
            () => OsxClipboard.SetFiles(fullPaths),
            () => LinuxClipboard.SetFiles(fullPaths));
    }

    // The app that pastes has a different current directory, so it needs full paths
    static List<string> GetFullPaths(IEnumerable<string> paths)
    {
        if (paths == null)
        {
            throw new ArgumentNullException(nameof(paths));
        }

        var fullPaths = paths.Select(Path.GetFullPath).ToList();
        if (fullPaths.Count == 0)
        {
            throw new ArgumentException("At least one path is required.", nameof(paths));
        }

        return fullPaths;
    }
}
