namespace TextCopy;

/// <inheritdoc />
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
}