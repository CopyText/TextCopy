using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace TextCopy;

/// <summary>
/// Extensions to <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Adds a singleton instance of <see cref="MockClipboard"/> as an
    /// <see cref="IClipboard"/> to <paramref name="services"/>.
    /// </summary>
    public static void InjectMockClipboard(this IServiceCollection services) =>
        services.AddSingleton<IClipboard>(_ => new MockClipboard());

    /// <summary>
    /// Adds a singleton instance of <see cref="Clipboard"/> as an
    /// <see cref="IClipboard"/> to <paramref name="services"/>.
    /// </summary>
    [UnsupportedOSPlatform("android")]
    [UnsupportedOSPlatform("ios")]
    [UnsupportedOSPlatform("tvos")]
    public static void InjectClipboard(this IServiceCollection services) =>
        services.AddSingleton<IClipboard>(provider =>
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Create("Browser")))
            {
#if NET6_0_OR_GREATER
                var jsRuntimeType = Type.GetType("Microsoft.JSInterop.IJSRuntime, Microsoft.JSInterop", false);
                if (jsRuntimeType == null)
                {
                    throw new("Running in Blazor but could not resolve JSInterop type.");
                }

                var jsRuntime = provider.GetService(jsRuntimeType);
                if (jsRuntime == null)
                {
                    throw new("Running in Blazor but could not get the JSInterop instance from the IServiceProvider.");
                }

                return new BlazorClipboard(jsRuntime);
#else
                // An app on an older version of .NET gets the .NET Standard build, which has no BlazorClipboard
                throw new("TextCopy requires .NET 10 or later when running in Blazor WebAssembly.");
#endif
            }

            return new Clipboard();
        });
}
