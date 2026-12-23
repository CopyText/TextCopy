namespace TextCopy;

/// <inheritdoc />
public class MockClipboard : IClipboard
{
    /// <inheritdoc />
    public virtual Task<string?> GetTextAsync(Cancel cancellation = default) =>
        Task.FromResult<string?>(null);

    /// <inheritdoc />
    public virtual string? GetText() =>
        null;

    /// <inheritdoc />
    public virtual Task SetTextAsync(string text, Cancel cancellation = default) =>
        Task.CompletedTask;

    /// <inheritdoc />
    public virtual void SetText(string text)
    {
    }
}