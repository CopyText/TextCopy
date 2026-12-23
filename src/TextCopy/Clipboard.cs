using System.Runtime.Versioning;

namespace TextCopy;

/// <inheritdoc />
[UnsupportedOSPlatform("browser")]
[UnsupportedOSPlatform("android")]
[UnsupportedOSPlatform("ios")]
[UnsupportedOSPlatform("tvos")]
public class Clipboard :
    IClipboard
{
    /// <inheritdoc />
    public virtual Task<string?> GetTextAsync(Cancel cancellation = default) =>
        ClipboardService.GetTextAsync(cancellation);

    /// <inheritdoc />
    public virtual string? GetText() =>
        ClipboardService.GetText();

    /// <inheritdoc />
    public virtual Task SetTextAsync(string text, Cancel cancellation = default) =>
        ClipboardService.SetTextAsync(text, cancellation);

    /// <inheritdoc />
    public virtual void SetText(string text) =>
        ClipboardService.SetText(text);

    /// <inheritdoc />
    public virtual Task<byte[]?> GetImageAsync(Cancel cancellation = default) =>
        ClipboardService.GetImageAsync(cancellation);

    /// <inheritdoc />
    public virtual byte[]? GetImage() =>
        ClipboardService.GetImage();

    /// <inheritdoc />
    public virtual Task SetImageAsync(byte[] png, Cancel cancellation = default) =>
        ClipboardService.SetImageAsync(png, cancellation);

    /// <inheritdoc />
    public virtual void SetImage(byte[] png) =>
        ClipboardService.SetImage(png);

    /// <inheritdoc />
    public virtual Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation = default) =>
        ClipboardService.GetFilesAsync(cancellation);

    /// <inheritdoc />
    public virtual IReadOnlyList<string> GetFiles() =>
        ClipboardService.GetFiles();

    /// <inheritdoc />
    public virtual Task SetFilesAsync(IEnumerable<string> paths, Cancel cancellation = default) =>
        ClipboardService.SetFilesAsync(paths, cancellation);

    /// <inheritdoc />
    public virtual void SetFiles(IEnumerable<string> paths) =>
        ClipboardService.SetFiles(paths);
}
