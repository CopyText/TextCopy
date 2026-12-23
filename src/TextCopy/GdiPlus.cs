using System.Runtime.InteropServices;

// Converts images on Windows. GDI+ is part of Windows, so this does not need a package.
static class GdiPlus
{
    static GdiPlus()
    {
        var input = new StartupInput
        {
            Version = 1
        };
        ThrowIfFailed(GdiplusStartup(out _, ref input, default));
    }

    // Copies the bitmap, so the result is still valid after the clipboard is closed.
    // Dispose has to be called on the result.
    public static IntPtr FromBitmap(IntPtr bitmap)
    {
        ThrowIfFailed(GdipCreateBitmapFromHBITMAP(bitmap, default, out var image));
        return image;
    }

    public static void Dispose(IntPtr image) =>
        GdipDisposeImage(image);

    public static byte[] ToPng(IntPtr image)
    {
        var stream = CreateStream(null, 0);
        try
        {
            ThrowIfFailed(GdipSaveImageToStream(image, stream, ref pngEncoder, default));

            Marshal.ThrowExceptionForHR(IStream_Size(stream, out var size));
            Marshal.ThrowExceptionForHR(IStream_Reset(stream));
            var bytes = new byte[size];
            Marshal.ThrowExceptionForHR(IStream_Read(stream, bytes, (uint) bytes.Length));
            return bytes;
        }
        finally
        {
            Marshal.Release(stream);
        }
    }

    // The contents of a CF_DIB: a BITMAPINFOHEADER and then the pixels.
    // Apps disagree on what transparency means in this format, and some show it as black. So this has
    // no transparency, and is what the image looks like on a white page.
    public static byte[] PngToDib(byte[] png)
    {
        // GDI+ reads from the stream until the image is disposed
        var stream = CreateStream(png, (uint) png.Length);
        IntPtr image = default;
        try
        {
            ThrowIfFailed(GdipCreateBitmapFromStream(stream, out image));
            return ToDib(image);
        }
        finally
        {
            if (image != default)
            {
                GdipDisposeImage(image);
            }

            Marshal.Release(stream);
        }
    }

    static byte[] ToDib(IntPtr image)
    {
        ThrowIfFailed(GdipGetImageWidth(image, out var width));
        ThrowIfFailed(GdipGetImageHeight(image, out var height));

        // Each row is padded to a multiple of 4 bytes
        var stride = checked((width * 3 + 3) / 4 * 4);
        var dib = new byte[checked(headerSize + stride * height)];
        WriteHeader(dib, width, height, stride * height);

        var area = new Area
        {
            Width = width,
            Height = height
        };
        var data = new BitmapData();
        ThrowIfFailed(GdipBitmapLockBits(image, ref area, lockForRead, format32BppArgb, ref data));
        try
        {
            var source = new byte[width * 4];
            for (var row = 0; row < height; row++)
            {
                Marshal.Copy(data.Pixels + row * data.Stride, source, 0, source.Length);

                // The rows of a DIB are stored from the bottom up
                var target = headerSize + (height - 1 - row) * stride;
                for (var index = 0; index < source.Length; index += 4)
                {
                    var alpha = source[index + 3];
                    dib[target++] = OnWhite(source[index], alpha);
                    dib[target++] = OnWhite(source[index + 1], alpha);
                    dib[target++] = OnWhite(source[index + 2], alpha);
                }
            }
        }
        finally
        {
            GdipBitmapUnlockBits(image, ref data);
        }

        return dib;
    }

    static byte OnWhite(byte color, byte alpha) =>
        (byte) ((color * alpha + 255 * (255 - alpha) + 127) / 255);

    static void WriteHeader(byte[] dib, int width, int height, int pixelBytes)
    {
        using var writer = new BinaryWriter(new MemoryStream(dib));
        writer.Write(headerSize);
        writer.Write(width);
        writer.Write(height);
        // Planes
        writer.Write((short) 1);
        // Bits per pixel
        writer.Write((short) 24);
        // Not compressed
        writer.Write(0);
        writer.Write(pixelBytes);
    }

    static IntPtr CreateStream(byte[]? bytes, uint length)
    {
        var stream = SHCreateMemStream(bytes, length);
        if (stream == default)
        {
            throw new OutOfMemoryException();
        }

        return stream;
    }

    static void ThrowIfFailed(int status)
    {
        if (status != 0)
        {
            throw new($"Could not convert the image. GDI+ status: {status}.");
        }
    }

    const int headerSize = 40;
    const uint lockForRead = 1;
    const int format32BppArgb = 0x26200A;

    static Guid pngEncoder = new("557cf406-1a04-11d3-9a73-0000f81ef32e");

    [StructLayout(LayoutKind.Sequential)]
    struct StartupInput
    {
        public uint Version;
        public IntPtr DebugEventCallback;
        public int SuppressBackgroundThread;
        public int SuppressExternalCodecs;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Area
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct BitmapData
    {
        public int Width;
        public int Height;
        public int Stride;
        public int PixelFormat;
        public IntPtr Pixels;
        public IntPtr Reserved;
    }

    [DllImport("gdiplus.dll")]
    static extern int GdiplusStartup(out IntPtr token, ref StartupInput input, IntPtr output);

    [DllImport("gdiplus.dll")]
    static extern int GdipCreateBitmapFromHBITMAP(IntPtr bitmap, IntPtr palette, out IntPtr image);

    [DllImport("gdiplus.dll")]
    static extern int GdipCreateBitmapFromStream(IntPtr stream, out IntPtr image);

    [DllImport("gdiplus.dll")]
    static extern int GdipSaveImageToStream(IntPtr image, IntPtr stream, ref Guid encoder, IntPtr parameters);

    [DllImport("gdiplus.dll")]
    static extern int GdipDisposeImage(IntPtr image);

    [DllImport("gdiplus.dll")]
    static extern int GdipGetImageWidth(IntPtr image, out int width);

    [DllImport("gdiplus.dll")]
    static extern int GdipGetImageHeight(IntPtr image, out int height);

    [DllImport("gdiplus.dll")]
    static extern int GdipBitmapLockBits(IntPtr image, ref Area area, uint flags, int format, ref BitmapData data);

    [DllImport("gdiplus.dll")]
    static extern int GdipBitmapUnlockBits(IntPtr image, ref BitmapData data);

    [DllImport("shlwapi.dll")]
    static extern IntPtr SHCreateMemStream(byte[]? bytes, uint length);

    [DllImport("shlwapi.dll")]
    static extern int IStream_Size(IntPtr stream, out ulong size);

    [DllImport("shlwapi.dll")]
    static extern int IStream_Reset(IntPtr stream);

    [DllImport("shlwapi.dll")]
    static extern int IStream_Read(IntPtr stream, byte[] bytes, uint length);
}
