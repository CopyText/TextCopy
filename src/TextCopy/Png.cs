static class Png
{
    static byte[] signature = [0x89, (byte) 'P', (byte) 'N', (byte) 'G', 0x0D, 0x0A, 0x1A, 0x0A];

    public static bool IsPng(byte[] bytes) =>
        bytes.Length > signature.Length &&
        bytes.Take(signature.Length).SequenceEqual(signature);

    // Checked on every platform, since only Windows reads the image. The others would accept anything,
    // and the app that pastes would then fail.
    public static void ThrowIfNotPng(byte[] png)
    {
        if (png == null)
        {
            throw new ArgumentNullException(nameof(png));
        }

        if (!IsPng(png))
        {
            throw new ArgumentException("The image must be the contents of a PNG file.", nameof(png));
        }
    }
}
