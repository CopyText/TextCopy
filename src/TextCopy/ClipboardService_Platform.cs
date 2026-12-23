using System.Runtime.InteropServices;

namespace TextCopy;

public static partial class ClipboardService
{
    static T OnPlatform<T>(Func<T> windows, Func<T> osx, Func<T> linux)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return windows();
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return osx();
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return linux();
        }

        throw new NotSupportedException();
    }

    static void OnPlatform(Action windows, Action osx, Action linux) =>
        OnPlatform(() => windows, () => osx, () => linux)();
}
