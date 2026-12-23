using System.Runtime.InteropServices;

static partial class WindowsClipboard
{
    public static async Task<byte[]?> GetImageAsync(Cancel cancellation)
    {
        var contents = new ImageContents();
        await UseClipboardAsync(() => InnerGetImage(contents), cancellation);
        return contents.ToPng();
    }

    public static byte[]? GetImage()
    {
        var contents = new ImageContents();
        UseClipboard(() => InnerGetImage(contents));
        return contents.ToPng();
    }

    public static Task SetImageAsync(byte[] png, Cancel cancellation)
    {
        // Converted first, so that a corrupt image does not empty the clipboard
        var dib = GdiPlus.PngToDib(png);
        return UseClipboardAsync(() => InnerSetImage(png, dib), cancellation);
    }

    public static void SetImage(byte[] png)
    {
        var dib = GdiPlus.PngToDib(png);
        UseClipboard(() => InnerSetImage(png, dib));
    }

    // Many apps only read a bitmap, and Windows does not convert a PNG to one. The PNG is for the apps
    // that support transparency.
    static void InnerSetImage(byte[] png, byte[] dib)
    {
        try
        {
            EmptyClipboard();
            SetBytes(pngFormat, png);
            SetBytes(cfDib, dib);
        }
        finally
        {
            CloseClipboard();
        }
    }

    static void InnerGetImage(ImageContents contents)
    {
        try
        {
            var png = GetBytes(pngFormat);
            if (png != null &&
                Png.IsPng(png))
            {
                contents.Png = png;
                return;
            }

            // Windows converts every other kind of bitmap to this one
            var bitmap = GetClipboardData(cfBitmap);
            if (bitmap != default)
            {
                contents.Image = GdiPlus.FromBitmap(bitmap);
            }
        }
        finally
        {
            CloseClipboard();
        }
    }

    // Creating a PNG from a large screenshot takes a while, so it is done after closing the clipboard
    class ImageContents
    {
        public byte[]? Png;
        public IntPtr Image;

        public byte[]? ToPng()
        {
            if (Image == default)
            {
                return Png;
            }

            try
            {
                return GdiPlus.ToPng(Image);
            }
            finally
            {
                GdiPlus.Dispose(Image);
            }
        }
    }

    const uint cfBitmap = 2;
    const uint cfDib = 8;

    // The name that browsers and Office use
    static uint pngFormat = RegisterClipboardFormat("PNG");

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern uint RegisterClipboardFormat(string name);
}
