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
            // Includes the null terminator
            hGlobal = Marshal.StringToHGlobalUni(text);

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

            // Some apps, for example Adobe Acrobat, supply an odd number of bytes. The last one is half a
            // char, so the division drops it.
            var length = GlobalSize(handle) / 2;

            // Trim the null terminator before creating the string, so that the text is only copied once
            while (length > 0 &&
                   Marshal.ReadInt16(pointer, (length - 1) * 2) == 0)
            {
                length--;
            }

            return Marshal.PtrToStringUni(pointer, length);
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