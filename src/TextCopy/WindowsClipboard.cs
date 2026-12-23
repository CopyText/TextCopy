using System.ComponentModel;
using System.Runtime.InteropServices;

static partial class WindowsClipboard
{
    public static Task SetTextAsync(string text, Cancel cancellation) =>
        UseClipboardAsync(() => InnerSet(text), cancellation);

    public static void SetText(string text) =>
        UseClipboard(() => InnerSet(text));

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

    // The action must close the clipboard
    static async Task UseClipboardAsync(Action action, Cancel cancellation)
    {
        for (var attempt = 1; !TryUseClipboard(attempt, action); attempt++)
        {
            await Task.Delay(RetryDelay(attempt), cancellation);
        }
    }

    // The action must close the clipboard
    static void UseClipboard(Action action)
    {
        for (var attempt = 1; !TryUseClipboard(attempt, action); attempt++)
        {
            Thread.Sleep(RetryDelay(attempt));
        }
    }

    static Lock exclusive = new();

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
        await UseClipboardAsync(() => text = InnerGet(), cancellation);
        return text;
    }

    public static string? GetText()
    {
        string? text = null;
        UseClipboard(() => text = InnerGet());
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

    // The clipboard must be open
    static byte[]? GetBytes(uint format)
    {
        var handle = GetClipboardData(format);
        if (handle == default)
        {
            return null;
        }

        var pointer = GlobalLock(handle);
        if (pointer == default)
        {
            return null;
        }

        try
        {
            var bytes = new byte[GlobalSize(handle)];
            Marshal.Copy(pointer, bytes, 0, bytes.Length);
            return bytes;
        }
        finally
        {
            GlobalUnlock(handle);
        }
    }

    // The clipboard must be open
    static void SetBytes(uint format, byte[] bytes)
    {
        // ReSharper disable once RedundantCast
        var handle = GlobalAlloc(moveable, (UIntPtr) (uint) bytes.Length);
        if (handle == default)
        {
            ThrowWin32();
        }

        try
        {
            var pointer = GlobalLock(handle);
            if (pointer == default)
            {
                ThrowWin32();
            }

            Marshal.Copy(bytes, 0, pointer, bytes.Length);
            GlobalUnlock(handle);

            if (SetClipboardData(format, handle) == default)
            {
                ThrowWin32();
            }

            // The clipboard owns the memory now
            handle = default;
        }
        finally
        {
            if (handle != default)
            {
                GlobalFree(handle);
            }
        }
    }

    // SetClipboardData requires this kind of memory
    const uint moveable = 2;

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalAlloc(uint flags, UIntPtr bytes);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalFree(IntPtr handle);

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
