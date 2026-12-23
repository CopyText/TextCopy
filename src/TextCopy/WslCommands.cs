// These use the raw streams as UTF-8. The Windows console code page is something else by default, and
// changing it would also change it for the terminal that the app is running in.
// They are passed to bash in double quotes, so they cannot contain any.
static class WslCommands
{
    public const string Read = "powershell.exe -NoProfile -Command '$bytes = [Text.Encoding]::UTF8.GetBytes([string] (Get-Clipboard -Raw)); [Console]::OpenStandardOutput().Write($bytes, 0, $bytes.Length)'";

    // Not clip.exe, since it guesses the encoding. It reads "Bush hid the facts" as Chinese.
    // Set-Clipboard fails for an empty string, but accepts null.
    public const string Write = "powershell.exe -NoProfile -Command '$text = [IO.StreamReader]::new([Console]::OpenStandardInput(), [Text.Encoding]::UTF8).ReadToEnd(); if ($text) { Set-Clipboard $text } else { Set-Clipboard $null }'";
}
