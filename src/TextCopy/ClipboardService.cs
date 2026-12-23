#if NET6_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Runtime.Versioning;

namespace TextCopy;

/// <summary>
/// Provides methods to place text, images, and files on, and retrieve them from, the system Clipboard.
/// </summary>
// Not SupportedOSPlatform, since that warns every caller that is not itself limited to those platforms.
// This only warns projects that target one of these.
[UnsupportedOSPlatform("browser")]
[UnsupportedOSPlatform("android")]
[UnsupportedOSPlatform("ios")]
[UnsupportedOSPlatform("tvos")]
public static partial class ClipboardService
{
    static Func<Cancel, Task<string?>> getAsyncFunc;
    static Func<string?> getFunc;

    /// <summary>
    /// Retrieves text data from the Clipboard.
    /// </summary>
    public static Task<string?> GetTextAsync(Cancel cancellation = default)
    {
        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled<string?>(cancellation);
        }

        return getAsyncFunc(cancellation);
    }

    /// <summary>
    /// Retrieves text data from the Clipboard.
    /// </summary>
    public static string? GetText() =>
        getFunc();

    static Func<string, Cancel, Task> setAsyncAction;
    static Action<string> setAction;

    static ClipboardService()
    {
#if NET6_0_OR_GREATER
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Create("Browser")))
        {
            throw new($"The static class ClipboardService is not supported on Blazor. Instead inject an {nameof(IClipboard)} using {nameof(ServiceExtensions)}.{nameof(ServiceExtensions.InjectClipboard)}.");
        }
#endif
        getAsyncFunc = CreateAsyncGet();
        getFunc = CreateGet();
        setAsyncAction = CreateAsyncSet();
        setAction = CreateSet();
    }

    /// <summary>
    /// Clears the Clipboard and then adds text data to it.
    /// </summary>
    public static Task SetTextAsync(string text, Cancel cancellation = default)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        if (cancellation.IsCancellationRequested)
        {
            return Task.FromCanceled(cancellation);
        }

        return setAsyncAction(text, cancellation);
    }

    /// <summary>
    /// Clears the Clipboard and then adds text data to it.
    /// </summary>
    public static void SetText(string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        setAction(text);
    }
}