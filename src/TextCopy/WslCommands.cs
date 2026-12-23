// These use the raw streams as UTF-8. The Windows console code page is something else by default, and
// changing it would also change it for the terminal that the app is running in.
// They are passed to bash in double quotes, so they cannot contain any. PowerShell is in single quotes,
// so it cannot contain those. It uses Write-Output for a string, since that does not need quotes.
static class WslCommands
{
    const string powerShell = "powershell.exe -NoProfile -Command ";

    // Without the preference, PowerShell reports success after an error
    const string forms = "$ErrorActionPreference = [Management.Automation.ActionPreference]::Stop; Add-Type -AssemblyName System.Windows.Forms, System.Drawing; ";

    public const string Read = powerShell + "'$bytes = [Text.Encoding]::UTF8.GetBytes([string] (Get-Clipboard -Raw)); [Console]::OpenStandardOutput().Write($bytes, 0, $bytes.Length)'";

    // Not clip.exe, since it guesses the encoding. It reads "Bush hid the facts" as Chinese.
    // Set-Clipboard fails for an empty string, but accepts null.
    public const string Write = powerShell + "'$text = [IO.StreamReader]::new([Console]::OpenStandardInput(), [Text.Encoding]::UTF8).ReadToEnd(); if ($text) { Set-Clipboard $text } else { Set-Clipboard $null }'";

    // Same as WindowsClipboard: prefer the PNG, since the bitmap has no transparency
    public const string ReadImage = powerShell + "'" + forms +
                                    "$stream = [Windows.Forms.Clipboard]::GetData((Write-Output PNG)); " +
                                    "if ($stream -isnot [IO.MemoryStream]) { " +
                                    "$image = [Windows.Forms.Clipboard]::GetImage(); " +
                                    "if ($null -eq $image) { exit 0 }; " +
                                    "$stream = [IO.MemoryStream]::new(); " +
                                    "$image.Save($stream, [Drawing.Imaging.ImageFormat]::Png) }; " +
                                    "$bytes = $stream.ToArray(); " +
                                    "[Console]::OpenStandardOutput().Write($bytes, 0, $bytes.Length)'";

    // Same as WindowsClipboard: a PNG, and a bitmap on a white background
    public const string WriteImage = powerShell + "'" + forms +
                                     "$stream = [IO.MemoryStream]::new(); " +
                                     "[Console]::OpenStandardInput().CopyTo($stream); " +
                                     "$image = [Drawing.Image]::FromStream($stream); " +
                                     "$bitmap = [Drawing.Bitmap]::new($image.Width, $image.Height, [Drawing.Imaging.PixelFormat]::Format24bppRgb); " +
                                     "$graphics = [Drawing.Graphics]::FromImage($bitmap); " +
                                     "$graphics.Clear([Drawing.Color]::White); " +
                                     "$graphics.DrawImage($image, 0, 0, $image.Width, $image.Height); " +
                                     "$data = [Windows.Forms.DataObject]::new(); " +
                                     "$data.SetData((Write-Output PNG), $false, $stream); " +
                                     "$data.SetImage($bitmap); " +
                                     "[Windows.Forms.Clipboard]::SetDataObject($data, $true)'";

    // PowerShell writes the Windows paths with a null after each, and wslpath converts them
    public static string ReadFiles(TempFile output, TempFile scratch) =>
        powerShell + "'" + forms +
        // An array even when there are no files, since that is otherwise null
        "$paths = @(foreach ($path in [Windows.Forms.Clipboard]::GetFileDropList()) { $path + [char] 0 }); " +
        "$bytes = [Text.Encoding]::UTF8.GetBytes([string]::Concat([string[]] $paths)); " +
        $"[Console]::OpenStandardOutput().Write($bytes, 0, $bytes.Length)' > {scratch.Quoted} && " +
        $"xargs -0 -r -n 1 wslpath -u < {scratch.Quoted} > {output.Quoted}";

    // The input has a null after each path, and wslpath writes a line for each
    public static string WriteFiles(TempFile input, TempFile scratch) =>
        $"xargs -0 -n 1 wslpath -w < {input.Quoted} > {scratch.Quoted} && " +
        powerShell + "'" + forms +
        "$text = [IO.StreamReader]::new([Console]::OpenStandardInput(), [Text.Encoding]::UTF8).ReadToEnd(); " +
        "$files = [Collections.Specialized.StringCollection]::new(); " +
        "$files.AddRange($text.Split([char[]] 10, [StringSplitOptions]::RemoveEmptyEntries)); " +
        $"[Windows.Forms.Clipboard]::SetFileDropList($files)' < {scratch.Quoted}";
}
