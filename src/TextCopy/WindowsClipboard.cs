using System.ComponentModel;
using System.Runtime.InteropServices;

static class WindowsClipboard
{
    public static async Task SetTextAsync(string text, Cancel cancellation)
    {
        for (var attempt = 1; !TryOpenClipboard(attempt); attempt++)
        {
            await Task.Delay(retryDelay, cancellation);
        }

        InnerSet(text);
    }

    public static void SetText(string text)
    {
        for (var attempt = 1; !TryOpenClipboard(attempt); attempt++)
        {
            Thread.Sleep(retryDelay);
        }

        InnerSet(text);
    }

    static void InnerSet(string text)
    {
        EmptyClipboard();
        IntPtr hGlobal = default;
        try
        {
            var bytes = (text.Length + 1) * 2;
            hGlobal = Marshal.AllocHGlobal(bytes);

            if (hGlobal == default)
            {
                ThrowWin32();
            }

            var target = GlobalLock(hGlobal);

            if (target == default)
            {
                ThrowWin32();
            }

            try
            {
                Marshal.Copy(text.ToCharArray(), 0, target, text.Length);
            }
            finally
            {
                GlobalUnlock(target);
            }

            if (SetClipboardData(cfUnicodeText, hGlobal) == default)
            {
                ThrowWin32();
            }

            hGlobal = default;
        }
        finally
        {
            if (hGlobal != default)
            {
                Marshal.FreeHGlobal(hGlobal);
            }

            CloseClipboard();
        }
    }

    const int maxAttempts = 10;
    const int retryDelay = 100;

    // An open clipboard belongs to the thread that opened it, and only that thread can close it.
    // Code after an await can run on another thread, so do not await between opening and closing.
    static bool TryOpenClipboard(int attempt)
    {
        if (OpenClipboard(default))
        {
            return true;
        }

        if (attempt == maxAttempts)
        {
            ThrowWin32();
        }

        return false;
    }

    public static async Task<string?> GetTextAsync(Cancel cancellation)
    {
        if (!IsClipboardFormatAvailable(cfUnicodeText))
        {
            return null;
        }

        for (var attempt = 1; !TryOpenClipboard(attempt); attempt++)
        {
            await Task.Delay(retryDelay, cancellation);
        }

        return InnerGet();
    }

    public static string? GetText()
    {
        if (!IsClipboardFormatAvailable(cfUnicodeText))
        {
            return null;
        }

        for (var attempt = 1; !TryOpenClipboard(attempt); attempt++)
        {
            Thread.Sleep(retryDelay);
        }

        return InnerGet();
    }

    static string? InnerGet()
    {
        IntPtr handle = default;

        IntPtr pointer = default;
        try
        {
            handle = GetClipboardData(cfUnicodeText);
            if (handle == default)
            {
                return null;
            }

            pointer = GlobalLock(handle);
            if (pointer == default)
            {
                return null;
            }

            var size = GlobalSize(handle);
            var buff = new byte[size];

            Marshal.Copy(pointer, buff, 0, size);

            // Some apps, for example Adobe Acrobat, supply an odd number of bytes. The last one is half a
            // char, so it would decode to U+FFFD and stop TrimEnd from removing the null terminator.
            var evenSize = size - size % 2;
            return Encoding.Unicode.GetString(buff, 0, evenSize).TrimEnd('\0');
        }
        finally
        {
            if (pointer != default)
            {
                GlobalUnlock(handle);
            }

            CloseClipboard();
        }
    }

    const uint cfUnicodeText = 13;

    static void ThrowWin32() =>
        throw new Win32Exception(Marshal.GetLastWin32Error());

    [DllImport("User32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool IsClipboardFormatAvailable(uint format);

    [DllImport("User32.dll", SetLastError = true)]
    static extern IntPtr GetClipboardData(uint uFormat);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalLock(IntPtr hMem);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GlobalUnlock(IntPtr hMem);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool OpenClipboard(IntPtr hWndNewOwner);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool CloseClipboard();

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetClipboardData(uint uFormat, IntPtr data);

    [DllImport("user32.dll")]
    static extern bool EmptyClipboard();

    [DllImport("Kernel32.dll", SetLastError = true)]
    static extern int GlobalSize(IntPtr hMem);
}