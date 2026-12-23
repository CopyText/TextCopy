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

    /// <inheritdoc />
    public virtual Task<byte[]?> GetImageAsync(Cancel cancellation = default) =>
        Task.FromResult<byte[]?>(null);

    /// <inheritdoc />
    public virtual byte[]? GetImage() =>
        null;

    /// <inheritdoc />
    public virtual Task SetImageAsync(byte[] png, Cancel cancellation = default) =>
        Task.CompletedTask;

    /// <inheritdoc />
    public virtual void SetImage(byte[] png)
    {
    }

    /// <inheritdoc />
    public virtual Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation = default) =>
        Task.FromResult<IReadOnlyList<string>>([]);

    /// <inheritdoc />
    public virtual IReadOnlyList<string> GetFiles() =>
        [];

    /// <inheritdoc />
    public virtual Task SetFilesAsync(IEnumerable<string> paths, Cancel cancellation = default) =>
        Task.CompletedTask;

    /// <inheritdoc />
    public virtual void SetFiles(IEnumerable<string> paths)
    {
    }
}
