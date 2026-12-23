[Platform("Win")]
public class WindowsClipboardTests
{
    // Adobe Acrobat puts one byte more than the null terminated text on the clipboard
    [Test]
    public async Task OddNumberOfBytes()
    {
        var bytes = Encoding.Unicode.GetBytes("Foo\0")
            .Append((byte) 0)
            .ToArray();
        SetUnicodeTextBytes(bytes);

        Assert.AreEqual("Foo", ClipboardService.GetText());
        Assert.AreEqual("Foo", await ClipboardService.GetTextAsync());
    }

    [Test]
    public void NoText()
    {
        WaitToOpenClipboard();
        ThrowIfFalse(EmptyClipboard());
        ThrowIfFalse(CloseClipboard());

        Assert.IsNull(ClipboardService.GetText());
    }

    [Test]
    public void TextAfterNullIsKept()
    {
        ClipboardService.SetText("Foo\0Bar");

        Assert.AreEqual("Foo\0Bar", ClipboardService.GetText());
    }

    [Test]
    public void LoneSurrogateIsKept()
    {
        ClipboardService.SetText("Foo\uD83CBar");

        Assert.AreEqual("Foo\uD83CBar", ClipboardService.GetText());
    }

    [Test]
    public void OnlyNulls()
    {
        SetUnicodeTextBytes(new byte[8]);

        Assert.AreEqual("", ClipboardService.GetText());
    }

    static void SetUnicodeTextBytes(byte[] bytes) =>
        SetBytes(unicodeText, bytes);

    public static byte[] GetBytes(uint format)
    {
        WaitToOpenClipboard();
        try
        {
            var handle = GetClipboardData(format);
            ThrowIfFalse(handle != IntPtr.Zero);
            var pointer = GlobalLock(handle);
            ThrowIfFalse(pointer != IntPtr.Zero);
            var bytes = new byte[(int) GlobalSize(handle)];
            Marshal.Copy(pointer, bytes, 0, bytes.Length);
            GlobalUnlock(handle);
            return bytes;
        }
        finally
        {
            CloseClipboard();
        }
    }

    public static void SetBytes(uint format, byte[] bytes)
    {
        WaitToOpenClipboard();
        try
        {
            ThrowIfFalse(EmptyClipboard());

            // The clipboard takes ownership of the memory, so it is not freed here
            var handle = GlobalAlloc(moveable, (UIntPtr) bytes.Length);
            var pointer = GlobalLock(handle);
            ThrowIfFalse(pointer != IntPtr.Zero);
            Marshal.Copy(bytes, 0, pointer, bytes.Length);
            GlobalUnlock(handle);

            ThrowIfFalse(SetClipboardData(format, handle) != IntPtr.Zero);
        }
        finally
        {
            CloseClipboard();
        }
    }

    // Another app can have the clipboard open, so keep trying for a while
    static void WaitToOpenClipboard() =>
        ThrowIfFalse(SpinWait.SpinUntil(() => OpenClipboard(IntPtr.Zero), TimeSpan.FromSeconds(5)));

    static void ThrowIfFalse(bool result)
    {
        if (!result)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    const uint moveable = 2;
    const uint unicodeText = 13;

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool OpenClipboard(IntPtr newOwner);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool EmptyClipboard();

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr SetClipboardData(uint format, IntPtr data);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr GetClipboardData(uint format);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool CloseClipboard();

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern UIntPtr GlobalSize(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalAlloc(uint flags, UIntPtr bytes);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalLock(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GlobalUnlock(IntPtr handle);
}
