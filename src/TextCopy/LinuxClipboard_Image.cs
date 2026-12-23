static partial class LinuxClipboard
{
    const string pngType = "image/png";

    public static byte[]? GetImage()
    {
        using var output = new TempFile();
        using var error = new TempFile();
        BashRunner.Run(GetImageCommand(output, error));
        return ToImage(File.ReadAllBytes(output.Path));
    }

    public static async Task<byte[]?> GetImageAsync(Cancel cancellation)
    {
        using var output = new TempFile();
        using var error = new TempFile();
        await BashRunner.RunAsync(GetImageCommand(output, error), cancellation);
        return ToImage(await File.ReadAllBytesAsync(output.Path, cancellation));
    }

    public static void SetImage(byte[] png)
    {
        using var input = new TempFile();
        using var error = new TempFile();
        File.WriteAllBytes(input.Path, png);
        BashRunner.Run(SetImageCommand(input, error));
    }

    public static async Task SetImageAsync(byte[] png, Cancel cancellation)
    {
        using var input = new TempFile();
        using var error = new TempFile();
        await File.WriteAllBytesAsync(input.Path, png, cancellation);
        await BashRunner.RunAsync(SetImageCommand(input, error), cancellation);
    }

    // When xclip placed something else on the clipboard, it supplies that for every type
    static byte[]? ToImage(byte[] bytes) =>
        Png.IsPng(bytes) ? bytes : null;

    static string GetImageCommand(TempFile output, TempFile error) =>
        isWsl
            ? $"{WslCommands.ReadImage} > {output.Quoted}"
            : XclipCommands.Read(pngType, output, error);

    static string SetImageCommand(TempFile input, TempFile error) =>
        isWsl
            ? $"{WslCommands.WriteImage} < {input.Quoted}"
            : XclipCommands.Write(pngType, input, error);
}
