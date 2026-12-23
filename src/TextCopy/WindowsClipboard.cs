using System.ComponentModel;
using System.Runtime.InteropServices;

static class WindowsClipboard
{
    public static async Task SetTextAsync(string text, Cancel cancellation)
    {
        for (var attempt = 1; !TryUseClipboard(attempt, () => InnerSet(text)); attempt++)
        {
            await Task.Delay(RetryDelay(attempt), cancellation);
        }
    }

    public static void SetText(string text)
    {
        for (var attempt = 1; !TryUseClipboard(attempt, () => InnerSet(text)); attempt++)
        {
            Thread.Sleep(RetryDelay(attempt));
        }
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

    const int maxAttempts = 15;

    // Most apps only hold the clipboard for a few milliseconds, so try again soon and then back off:
    // 2, 4, 8 and so on up to 100 ms, for a total of about a second
    static int RetryDelay(int attempt) =>
        Math.Min(1 << attempt, 100);

    static object exclusive = new();

    // An open clipboard belongs to the thread that opened it, and only that thread can close it.
    // Code after an await can run on another thread, so do not await between opening and closing.
    // The action must close the clipboard.
    static bool TryUseClipboard(int attempt, Action action)
    {
        // So that threads in this process queue here, rather than using up their attempts on each other
        lock (exclusive)
        {
            // Windows only keeps out callers with a different window. Two callers that both pass no
            // window can have the clipboard open together, and then free memory the other is using.
            var window = CreateWindowEx(0, "STATIC", null, 0, 0, 0, 0, 0, messageOnly, default, default, default);
            try
            {
                if (OpenClipboard(window))
                {
                    action();
                    return true;
                }

                if (attempt == maxAttempts)
                {
                    ThrowWin32();
                }

                return false;
            }
            finally
            {
                DestroyWindow(window);
            }
        }
    }

    public static async Task<string?> GetTextAsync(Cancel cancellation)
    {
        string? text = null;
        for (var attempt = 1; !TryUseClipboard(attempt, () => text = InnerGet()); attempt++)
        {
            await Task.Delay(RetryDelay(attempt), cancellation);
        }

        return text;
    }

    public static string? GetText()
    {
        string? text = null;
        for (var attempt = 1; !TryUseClipboard(attempt, () => text = InnerGet()); attempt++)
        {
            Thread.Sleep(RetryDelay(attempt));
        }

        return text;
    }

    static string? InnerGet()
    {
        IntPtr handle = default;

        IntPtr pointer = default;
        try
        {
            // Only checked once the clipboard is open, since another app that is part way through
            // replacing the text has already removed the old text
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

    // HWND_MESSAGE: the window is never shown, and gets no broadcast messages
    static IntPtr messageOnly = new(-3);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern IntPtr CreateWindowEx(uint extendedStyle, string className, string? windowName, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr parameter);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool DestroyWindow(IntPtr window);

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