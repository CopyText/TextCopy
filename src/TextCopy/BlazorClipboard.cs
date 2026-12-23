#if NET6_0_OR_GREATER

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

        return method.MakeGenericMethod(typeof(string));
    }

    async Task<string?> Invoke(string identifier, object[] arguments, Cancel cancellation)
    {
        // Passing a token replaces the default timeout of the runtime, so only do that for a real one
        if (cancellation.CanBeCanceled)
        {
            return await (ValueTask<string>) invokeAsyncWithCancellation.Invoke(jsRuntime, new object[] {identifier, cancellation, arguments})!;
        }

        return await (ValueTask<string>) invokeAsync.Invoke(jsRuntime, new object[] {identifier, arguments})!;
    }

    /// <inheritdoc />
    public virtual Task<string?> GetTextAsync(Cancel cancellation = default) =>
        Invoke("navigator.clipboard.readText", Array.Empty<object>(), cancellation);

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="GetTextAsync"/>.
    /// </summary>
    public virtual string? GetText() =>
        throw new NotSupportedException($"The browser clipboard is asynchronous, so {nameof(GetText)} is not supported on Blazor. Use {nameof(GetTextAsync)} instead.");

    /// <inheritdoc />
    public virtual Task SetTextAsync(string text, Cancel cancellation = default) =>
        Invoke("navigator.clipboard.writeText", new object[] {text}, cancellation);

    /// <summary>
    /// Not supported, since the browser clipboard is asynchronous. Use <see cref="SetTextAsync"/>.
    /// </summary>
    public virtual void SetText(string text) =>
        throw new NotSupportedException($"The browser clipboard is asynchronous, so {nameof(SetText)} is not supported on Blazor. Use {nameof(SetTextAsync)} instead.");
}
#endif