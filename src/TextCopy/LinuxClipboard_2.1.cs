#if NETSTANDARD2_1 || NET5_0_OR_GREATER

static class LinuxClipboard
{
    static bool isWsl;

    static LinuxClipboard() =>
        isWsl = Environment.GetEnvironmentVariable("WSL_DISTRO_NAME") != null;

    public static async Task SetTextAsync(string text, Cancel cancellation)
    {
        var tempFileName = Path.GetTempFileName();
        await InnerSetTextAsync(tempFileName, text, cancellation);
    }

    public static void SetText(string text)
    {
        var tempFileName = Path.GetTempFileName();
        InnerSetText(tempFileName, text);
    }

    static void InnerSetText(string tempFileName, string text)
    {
        try
        {
            File.WriteAllText(tempFileName, text);

            if (isWsl)
            {
                BashRunner.Run($"clip.exe < {BashRunner.Quote(tempFileName)}");
            }
            else
            {
                BashRunner.Run($"xsel -i --clipboard < {BashRunner.Quote(tempFileName)}");
            }
        }
        finally
        {
            File.Delete(tempFileName);
        }
    }

    static async Task InnerSetTextAsync(string tempFileName, string text, Cancel cancellation)
    {
        try
        {
            await File.WriteAllTextAsync(tempFileName, text, cancellation);

            if (isWsl)
            {
                await BashRunner.RunAsync($"clip.exe < {BashRunner.Quote(tempFileName)}", cancellation);
            }
            else
            {
                await BashRunner.RunAsync($"xsel -i --clipboard < {BashRunner.Quote(tempFileName)}", cancellation);
            }
        }
        finally
        {
            File.Delete(tempFileName);
        }
    }

    public static string? GetText()
    {
        var tempFileName = Path.GetTempFileName();
        try
        {
            InnerGetText(tempFileName);
            return File.ReadAllText(tempFileName);
        }
        finally
        {
            File.Delete(tempFileName);
        }
    }

    public static async Task<string?> GetTextAsync(Cancel cancellation)
    {
        var tempFileName = Path.GetTempFileName();
        try
        {
            await InnerGetTextAsync(tempFileName, cancellation);
            return await File.ReadAllTextAsync(tempFileName, cancellation);
        }
        finally
        {
            File.Delete(tempFileName);
        }
    }

    static void InnerGetText(string tempFileName)
    {
        if (isWsl)
        {
            BashRunner.Run($"powershell.exe -NoProfile Get-Clipboard  > {BashRunner.Quote(tempFileName)}");
        }
        else
        {
            BashRunner.Run($"xsel -o --clipboard  > {BashRunner.Quote(tempFileName)}");
        }
    }

    static async Task InnerGetTextAsync(string tempFileName, Cancel cancellation)
    {
        if (isWsl)
        {
            await BashRunner.RunAsync($"powershell.exe -NoProfile Get-Clipboard  > {BashRunner.Quote(tempFileName)}", cancellation);
        }
        else
        {
            await BashRunner.RunAsync($"xsel -o --clipboard  > {BashRunner.Quote(tempFileName)}", cancellation);
        }
    }
}
#endif
