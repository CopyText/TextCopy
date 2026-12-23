using System.Runtime.InteropServices;

// Everything AppKit returns here is autoreleased, so each public method has its own pool
static partial class OsxClipboard
{
    public static byte[]? GetImage()
    {
        var pool = objc_autoreleasePoolPush();
        try
        {
            var data = GetData("public.png");
            if (data == default)
            {
                // Some apps only supply a TIFF
                data = TiffToPng(GetData("public.tiff"));
            }

            if (data == default)
            {
                return null;
            }

            var bytes = new byte[(int) Send(data, "length")];
            Marshal.Copy(Send(data, "bytes"), bytes, 0, bytes.Length);
            return bytes;
        }
        finally
        {
            objc_autoreleasePoolPop(pool);
        }
    }

    static IntPtr GetData(string type) =>
        Send(generalPasteboard, "dataForType:", ToNsString(type));

    static IntPtr TiffToPng(IntPtr tiff)
    {
        if (tiff == default)
        {
            return default;
        }

        // Both of these return nil for an image that is not valid
        var image = Send(objc_getClass("NSBitmapImageRep"), "imageRepWithData:", tiff);
        var properties = Send(objc_getClass("NSDictionary"), "dictionary");
        return objc_msgSend(image, sel_registerName("representationUsingType:properties:"), bitmapImageFileTypePng, properties);
    }

    public static void SetImage(byte[] png)
    {
        var pool = objc_autoreleasePoolPush();
        try
        {
            // Copies the bytes
            var data = objc_msgSend(objc_getClass("NSData"), sel_registerName("dataWithBytes:length:"), png, new(png.Length));
            var type = ToNsString("public.png");
            objc_msgSend(generalPasteboard, clearContentsRegister);
            if (!objc_msgSend_bool(generalPasteboard, sel_registerName("setData:forType:"), data, type))
            {
                throw new("Could not write the image to the macOS pasteboard.");
            }
        }
        finally
        {
            objc_autoreleasePoolPop(pool);
        }
    }

    public static IReadOnlyList<string> GetFiles()
    {
        var pool = objc_autoreleasePoolPush();
        try
        {
            var paths = new List<string>();
            var types = Send(objc_getClass("NSArray"), "arrayWithObject:", objc_getClass("NSURL"));
            var urls = objc_msgSend(generalPasteboard, sel_registerName("readObjectsForClasses:options:"), types, default(IntPtr));
            var count = (int) Send(urls, "count");
            for (var index = 0; index < count; index++)
            {
                var url = Send(urls, "objectAtIndex:", new(index));

                // A link that was copied from a browser is also a URL
                if (!objc_msgSend_bool(url, sel_registerName("isFileURL")))
                {
                    continue;
                }

                var path = Marshal.PtrToStringAnsi(Send(Send(url, "path"), "UTF8String"));
                if (path != null)
                {
                    paths.Add(path);
                }
            }

            return paths;
        }
        finally
        {
            objc_autoreleasePoolPop(pool);
        }
    }

    public static void SetFiles(List<string> paths)
    {
        var pool = objc_autoreleasePoolPush();
        try
        {
            var urls = Send(objc_getClass("NSMutableArray"), "array");
            foreach (var path in paths)
            {
                Send(urls, "addObject:", Send(objc_getClass("NSURL"), "fileURLWithPath:", ToNsString(path)));
            }

            objc_msgSend(generalPasteboard, clearContentsRegister);
            if (!objc_msgSend_bool(generalPasteboard, sel_registerName("writeObjects:"), urls))
            {
                throw new("Could not write the files to the macOS pasteboard.");
            }
        }
        finally
        {
            objc_autoreleasePoolPop(pool);
        }
    }

    static IntPtr ToNsString(string text) =>
        objc_msgSend(nsString, sel_registerName("stringWithUTF8String:"), text);

    static IntPtr Send(IntPtr receiver, string selector) =>
        objc_msgSend(receiver, sel_registerName(selector));

    static IntPtr Send(IntPtr receiver, string selector, IntPtr argument) =>
        objc_msgSend(receiver, sel_registerName(selector), argument);

    // NSBitmapImageFileTypePNG
    static IntPtr bitmapImageFileTypePng = new(4);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit")]
    static extern IntPtr objc_msgSend(IntPtr receiver, IntPtr selector, byte[] bytes, IntPtr length);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit", EntryPoint = "objc_msgSend")]
    [return: MarshalAs(UnmanagedType.I1)]
    static extern bool objc_msgSend_bool(IntPtr receiver, IntPtr selector);

    [DllImport("/System/Library/Frameworks/AppKit.framework/AppKit", EntryPoint = "objc_msgSend")]
    [return: MarshalAs(UnmanagedType.I1)]
    static extern bool objc_msgSend_bool(IntPtr receiver, IntPtr selector, IntPtr argument);
}
