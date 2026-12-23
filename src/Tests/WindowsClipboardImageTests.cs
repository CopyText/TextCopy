[Platform("Win")]
public class WindowsClipboardImageTests
{
    // Many apps, for example Paint, only read a bitmap
    [Test]
    public void AlsoSetsBitmap()
    {
        ClipboardService.SetImage(ImageTests.Png);

        // Blue, green, red, from the bottom row up, with each row padded to a multiple of 4 bytes.
        // The transparent pixels are on a white background.
        byte[] expected =
        [
            0, 255, 0, 3, 2, 1, 255, 255, 255, 0, 0, 0,
            0, 0, 255, 255, 127, 127, 255, 255, 255, 0, 0, 0
        ];
        Assert.AreEqual(expected, GetBitmapPixels());
    }

    // For example a screenshot
    [Test]
    public async Task BitmapWithoutPng()
    {
        byte[] pixels =
        [
            1, 2, 3, 4, 5, 6, 0, 0,
            7, 8, 9, 10, 11, 12, 0, 0
        ];

        SetBitmap(2, 2, pixels);
        var png = ClipboardService.GetImage()!;
        Assert.AreEqual(png, await ClipboardService.GetImageAsync());

        // Converts it back, to check that the PNG has the same pixels
        ClipboardService.SetImage(png);
        Assert.AreEqual(pixels, GetBitmapPixels());
    }

    [Test]
    public void CorruptPngKeepsTheClipboard()
    {
        ClipboardService.SetText("Before");

        var corrupt = ImageTests.Png.Take(20).ToArray();
        Assert.Throws<Exception>(() => ClipboardService.SetImage(corrupt));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public void LargeImage()
    {
        const int width = 3840;
        const int height = 2160;
        var pixels = new byte[width * 3 * height];
        new Random(1).NextBytes(pixels);
        SetBitmap(width, height, pixels);

        var png = ClipboardService.GetImage()!;
        ClipboardService.SetImage(png);

        // Not AreEqual, since that is slow for this many bytes
        Assert.IsTrue(pixels.SequenceEqual(GetBitmapPixels()));
    }

    static void SetBitmap(int width, int height, byte[] pixels)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(headerSize);
        writer.Write(width);
        writer.Write(height);
        writer.Write((short) 1);
        writer.Write((short) 24);
        writer.Write(new byte[headerSize - (int) stream.Length]);
        writer.Write(pixels);
        WindowsClipboardTests.SetBytes(bitmap, stream.ToArray());
    }

    static byte[] GetBitmapPixels() =>
        WindowsClipboardTests.GetBytes(bitmap).Skip(headerSize).ToArray();

    const uint bitmap = 8;
    const int headerSize = 40;
}
