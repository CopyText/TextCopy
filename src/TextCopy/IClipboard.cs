using System.Runtime.Versioning;

namespace TextCopy;

/// <summary>
/// Provides methods to place text, images, and files on, and retrieve them from, the system Clipboard.
/// </summary>
public interface IClipboard
{
    /// <summary>
    /// Retrieves text data from the Clipboard.
    /// </summary>
    public Task<string?> GetTextAsync(Cancel cancellation = default);

    /// <summary>
    /// Retrieves text data from the Clipboard.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public string? GetText();

    /// <summary>
    /// Clears the Clipboard and then adds text data to it.
    /// </summary>
    public Task SetTextAsync(string text, Cancel cancellation = default);

    /// <summary>
    /// Clears the Clipboard and then adds text data to it.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public void SetText(string text);

    /// <summary>
    /// Retrieves an image from the Clipboard, as the contents of a PNG file.
    /// Returns null if the Clipboard does not contain an image.
    /// </summary>
    public Task<byte[]?> GetImageAsync(Cancel cancellation = default);

    /// <summary>
    /// Retrieves an image from the Clipboard, as the contents of a PNG file.
    /// Returns null if the Clipboard does not contain an image.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public byte[]? GetImage();

    /// <summary>
    /// Clears the Clipboard and then adds an image to it.
    /// </summary>
    /// <param name="png">The contents of a PNG file.</param>
    /// <param name="cancellation">Cancels the operation.</param>
    public Task SetImageAsync(byte[] png, Cancel cancellation = default);

    /// <summary>
    /// Clears the Clipboard and then adds an image to it.
    /// </summary>
    /// <param name="png">The contents of a PNG file.</param>
    [UnsupportedOSPlatform("browser")]
    public void SetImage(byte[] png);

    /// <summary>
    /// Retrieves the full paths of the files and directories on the Clipboard.
    /// Returns an empty list if the Clipboard does not contain any.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation = default);

    /// <summary>
    /// Retrieves the full paths of the files and directories on the Clipboard.
    /// Returns an empty list if the Clipboard does not contain any.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public IReadOnlyList<string> GetFiles();

    /// <summary>
    /// Clears the Clipboard and then adds files to it, as copying them in a file manager does.
    /// </summary>
    /// <param name="paths">The files and directories. Relative paths are resolved using the current directory.</param>
    /// <param name="cancellation">Cancels the operation.</param>
    [UnsupportedOSPlatform("browser")]
    public Task SetFilesAsync(IEnumerable<string> paths, Cancel cancellation = default);

    /// <summary>
    /// Clears the Clipboard and then adds files to it, as copying them in a file manager does.
    /// </summary>
    /// <param name="paths">The files and directories. Relative paths are resolved using the current directory.</param>
    [UnsupportedOSPlatform("browser")]
    public void SetFiles(IEnumerable<string> paths);
}
