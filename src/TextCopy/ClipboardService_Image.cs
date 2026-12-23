namespace TextCopy;

public static partial class ClipboardService
{
    /// <summary>
    /// Retrieves an image from the Clipboard, as the contents of a PNG file.
    /// Returns null if the Clipboard does not contain an image.
    /// </summary>
    public static Task<byte[]?> GetImageAsync(Cancel cancellation = default)
    {
        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled<byte[]?>(cancellation);
        }

        return OnPlatform(
            () => WindowsClipboard.GetImageAsync(cancellation),
            () => Task.FromResult(OsxClipboard.GetImage()),
            () => LinuxClipboard.GetImageAsync(cancellation));
    }

    /// <summary>
    /// Retrieves an image from the Clipboard, as the contents of a PNG file.
    /// Returns null if the Clipboard does not contain an image.
    /// </summary>
    public static byte[]? GetImage() =>
        OnPlatform(
            () => WindowsClipboard.GetImage(),
            () => OsxClipboard.GetImage(),
            () => LinuxClipboard.GetImage());

    /// <summary>
    /// Clears the Clipboard and then adds an image to it.
    /// </summary>
    /// <param name="png">The contents of a PNG file.</param>
    /// <param name="cancellation">Cancels the operation.</param>
    public static Task SetImageAsync(byte[] png, Cancel cancellation = default)
    {
        Png.ThrowIfNotPng(png);

        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled(cancellation);
        }

        return OnPlatform(
            () => WindowsClipboard.SetImageAsync(png, cancellation),
            () =>
            {
                OsxClipboard.SetImage(png);
                return Task.CompletedTask;
            },
            () => LinuxClipboard.SetImageAsync(png, cancellation));
    }

    /// <summary>
    /// Clears the Clipboard and then adds an image to it.
    /// </summary>
    /// <param name="png">The contents of a PNG file.</param>
    public static void SetImage(byte[] png)
    {
        Png.ThrowIfNotPng(png);

        OnPlatform(
            () => WindowsClipboard.SetImage(png),
            () => OsxClipboard.SetImage(png),
            () => LinuxClipboard.SetImage(png));
    }
}
