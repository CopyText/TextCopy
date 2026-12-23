#if NET6_0_OR_GREATER
using System.Runtime.Versioning;

namespace TextCopy;

/// <inheritdoc />
public class BlazorClipboard :
    IClipboard
{
    object jsRuntime;
    MethodInfo invokeAsync;
    MethodInfo invokeAsyncWithCancellation;

    /// <summary>
    /// Construct a new instance.
    /// </summary>
    public BlazorClipboard(object jsRuntime)
    {
        this.jsRuntime = jsRuntime;

        // System.Threading.Tasks.ValueTask`1[TValue] InvokeAsync[TValue](System.String, System.Object[])
        invokeAsync = GetInvokeAsync(typeof(string), typeof(object[]));

        // System.Threading.Tasks.ValueTask`1[TValue] InvokeAsync[TValue](System.String, System.Threading.CancellationToken, System.Object[])
        invokeAsyncWithCancellation = GetInvokeAsync(typeof(string), typeof(Cancel), typeof(object[]));
    }

    MethodInfo GetInvokeAsync(params Type[] types)
    {
        var type = jsRuntime.GetType();
        var method = type.GetMethod("InvokeAsync", types);
        if (method == null)
        {
            var methodNames = type.GetMethods().Select(_ => _.ToString());
            throw new($"Unable to find InvokeAsync on {type.FullName}. Methods:{Environment.NewLine}{string.Join(Environment.NewLine, methodNames)}");
        }

        return method;
    }

    async Task<T?> Invoke<T>(string identifier, object[] arguments, Cancel cancellation)
        where T : class
    {
        // Passing a token replaces the default timeout of the runtime, so only do that for a real one
        if (cancellation.CanBeCanceled)
        {
            return await (ValueTask<T>) invokeAsyncWithCancellation.MakeGenericMethod(typeof(T)).Invoke(jsRuntime, [identifier, cancellation, arguments])!;
        }

        return await (ValueTask<T>) invokeAsync.MakeGenericMethod(typeof(T)).Invoke(jsRuntime, [identifier, arguments])!;
    }

    /// <inheritdoc />
    public virtual Task<string?> GetTextAsync(Cancel cancellation = default) =>
        Invoke<string>("navigator.clipboard.readText", [], cancellation);

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="GetTextAsync"/>.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual string? GetText() =>
        throw SyncNotSupported(nameof(GetText));

    /// <inheritdoc />
    public virtual Task SetTextAsync(string text, Cancel cancellation = default) =>
        Invoke<string>("navigator.clipboard.writeText", [text], cancellation);

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="SetTextAsync"/>.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual void SetText(string text) =>
        throw SyncNotSupported(nameof(SetText));

    // The browser only accepts images as JavaScript objects, which .NET cannot create before .NET 10
    const string imageModule =
        """
        globalThis.textCopy = {
            readImage: async () => {
                for (const item of await navigator.clipboard.read()) {
                    if (item.types.includes('image/png')) {
                        const blob = await item.getType('image/png');
                        return new Uint8Array(await blob.arrayBuffer());
                    }
                }
                return null;
            },
            writeImage: async png => {
                const blob = new Blob([png], { type: 'image/png' });
                await navigator.clipboard.write([new ClipboardItem({ 'image/png': blob })]);
            }
        };
        """;

    static string imageModuleUrl = $"data:text/javascript,{Uri.EscapeDataString(imageModule)}";

    // The browser only runs a module the first time it is imported, so this is cheap to repeat
    Task ImportImageModule(Cancel cancellation) =>
        Invoke<object>("import", [imageModuleUrl], cancellation);

    /// <inheritdoc />
    public virtual async Task<byte[]?> GetImageAsync(Cancel cancellation = default)
    {
        await ImportImageModule(cancellation);
        return await Invoke<byte[]>("textCopy.readImage", [], cancellation);
    }

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="GetImageAsync"/>.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual byte[]? GetImage() =>
        throw SyncNotSupported(nameof(GetImage));

    /// <inheritdoc />
    public virtual async Task SetImageAsync(byte[] png, Cancel cancellation = default)
    {
        Png.ThrowIfNotPng(png);
        await ImportImageModule(cancellation);
        await Invoke<object>("textCopy.writeImage", [png], cancellation);
    }

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="SetImageAsync"/>.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual void SetImage(byte[] png) =>
        throw SyncNotSupported(nameof(SetImage));

    /// <summary>
    /// Not supported, since a browser does not give a page access to file paths.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual Task<IReadOnlyList<string>> GetFilesAsync(Cancel cancellation = default) =>
        throw FilesNotSupported();

    /// <summary>
    /// Not supported, since a browser does not give a page access to file paths.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual IReadOnlyList<string> GetFiles() =>
        throw FilesNotSupported();

    /// <summary>
    /// Not supported, since a browser does not give a page access to file paths.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual Task SetFilesAsync(IEnumerable<string> paths, Cancel cancellation = default) =>
        throw FilesNotSupported();

    /// <summary>
    /// Not supported, since a browser does not give a page access to file paths.
    /// </summary>
    [UnsupportedOSPlatform("browser")]
    public virtual void SetFiles(IEnumerable<string> paths) =>
        throw FilesNotSupported();

    static NotSupportedException SyncNotSupported(string method) =>
        new($"The browser clipboard is asynchronous, so {method} is not supported on Blazor. Use {method}Async instead.");

    static NotSupportedException FilesNotSupported() =>
        new("A browser does not give a page access to file paths, so files are not supported on Blazor.");
}
#endif
