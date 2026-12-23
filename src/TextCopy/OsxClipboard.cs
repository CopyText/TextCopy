#if NETSTANDARD || NETFRAMEWORK || NET5_0_OR_GREATER
using System.Runtime.InteropServices;

static partial class OsxClipboard
{
    static IntPtr nsString = objc_getClass("NSString");
    static IntPtr nsPasteboard = objc_getClass("NSPasteboard");
    static IntPtr nsStringPboardType;
    static IntPtr utfTextType;
    static IntPtr generalPasteboard;
    static IntPtr initWithUtf8Register = sel_registerName("initWithUTF8String:");
    static IntPtr allocRegister = sel_registerName("alloc");
    static IntPtr setStringRegister = sel_registerName("setString:forType:");
    static IntPtr stringForTypeRegister = sel_registerName("stringForType:");
    static IntPtr utf8Register = sel_registerName("UTF8String");
    static IntPtr generalPasteboardRegister = sel_registerName("generalPasteboard");
    static IntPtr clearContentsRegister = sel_registerName("clearContents");

    static OsxClipboard()
    {
        utfTextType = objc_msgSend(objc_msgSend(nsString, allocRegister), initWithUtf8Register, "public.utf8-plain-text");
        nsStringPboardType = objc_msgSend(objc_msgSend(nsString, allocRegister), initWithUtf8Register, "NSStringPboardType");

        generalPasteboard = objc_msgSend(nsPasteboard, generalPasteboardRegister);
    }

    // AppKit returns the text in autoreleased objects. A .NET thread has no autorelease pool, so
    // without this one they are not freed until the thread exits.
    public static string? GetText()
    {
        var pool = objc_autoreleasePoolPush();
        try
        {
            var ptr = objc_msgSend(generalPasteboard, stringForTypeRegister, nsStringPboardType);
            var charArray = objc_msgSend(ptr, utf8Register);
            return Marshal.PtrToStringAnsi(charArray);
        }
        finally
        {
            objc_autoreleasePoolPop(pool);
        }
    }

    public static Task<string?> GetTextAsync(Cancel cancellation) =>
        Task.FromResult(GetText());

    public static void SetText(string text)
    {
        IntPtr str = default;
        var pool = objc_autoreleasePoolPush();
        try
        {
            str = objc_msgSend(objc_msgSend(nsString, allocRegister), initWithUtf8Register, text);
            objc_msgSend(generalPasteboard, clearContentsRegister);
            if (!objc_msgSend_bool(generalPasteboard, setStringRegister, str, utfTextType))
            {
                throw new("Could not write text to the macOS pasteboard.");
            }
        }
        finally
        {
            if (str != default)
            {
                objc_msgSend(str, sel_registerName("release"));
            }

            objc_autoreleasePoolPop(pool);
        }
    }

    public static Task SetTextAsync(string text, Cancel cancellation)
    {
        SetText(text);
        return Task.CompletedTask;
    }

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_getClass(string className);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, string arg1);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, IntPtr arg1);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, IntPtr arg1, IntPtr arg2);

    // For methods that return an Objective-C BOOL, which is one byte
    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit", EntryPoint = "objc_msgSend")]
    [return: MarshalAs(UnmanagedType.I1)]
    static extern bool objc_msgSend_bool(IntPtr receiver, IntPtr selector, IntPtr arg1, IntPtr arg2);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr sel_registerName(string selectorName);

    [DllImport("/usr/lib/libobjc.A.dylib")]
    static extern IntPtr objc_autoreleasePoolPush();

    [DllImport("/usr/lib/libobjc.A.dylib")]
    static extern void objc_autoreleasePoolPop(IntPtr pool);
}
#endif