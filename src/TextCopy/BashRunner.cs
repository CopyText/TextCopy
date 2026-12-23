#if NETSTANDARD || NETFRAMEWORK || NET5_0_OR_GREATER

static class BashRunner
{
    public static string Run(string commandLine)
    {
        var arguments = $"-c \"{commandLine}\"";
        using var process = StartBash(arguments, out var outputBuilder, out var errorBuilder);
        if (!process.DoubleWaitForExit())
        {
            // Disposing does not stop the process
            process.Kill(true);
            var timeoutError = $@"Process timed out. Command line: bash {arguments}.
Output: {outputBuilder}
Error: {errorBuilder}";
            throw new(timeoutError);
        }

        return GetResult(process, arguments, outputBuilder, errorBuilder);
    }

    public static async Task<string> RunAsync(string commandLine, Cancel cancellation)
    {
        var arguments = $"-c \"{commandLine}\"";
        using var process = StartBash(arguments, out var outputBuilder, out var errorBuilder);

        try
        {
            await process.WaitForExitAsync(cancellation);
        }
        catch (OperationCanceledException)
        {
            // Disposing does not stop the process, so it could still change the clipboard later
            process.Kill(true);
            throw;
        }

        return GetResult(process, arguments, outputBuilder, errorBuilder);
    }

    // Without quotes bash splits a path that contains a space, for example when TMPDIR has one
    public static string Quote(string path) =>
        $"'{path.Replace("'", @"'\''")}'";

    static Process StartBash(string arguments, out StringBuilder outputBuilder, out StringBuilder errorBuilder)
    {
        var output = new StringBuilder();
        var error = new StringBuilder();
        var process = new Process
        {
            StartInfo = new()
            {
                FileName = "bash",
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = false,
            }
        };
        process.Start();
        process.OutputDataReceived += (_, args) => { output.AppendLine(args.Data); };
        process.BeginOutputReadLine();
        process.ErrorDataReceived += (_, args) => { error.AppendLine(args.Data); };
        process.BeginErrorReadLine();
        outputBuilder = output;
        errorBuilder = error;
        return process;
    }

    static string GetResult(Process process, string arguments, StringBuilder outputBuilder, StringBuilder errorBuilder)
    {
        if (process.ExitCode == 0)
        {
            return outputBuilder.ToString();
        }

        // 127 is how bash reports that a command does not exist
        if (process.ExitCode == 127)
        {
            foreach (var tool in new[] {"xsel", "xclip"})
            {
                if (arguments.Contains($"{tool} -"))
                {
                    throw new($@"{tool} was not found. TextCopy uses it to access the clipboard on Linux, so it needs to be installed. For example: sudo apt-get install {tool}
See https://github.com/CopyText/TextCopy#linux
Command line: bash {arguments}.
Error: {errorBuilder}");
                }
            }
        }

        var error = $@"Could not execute process. Command line: bash {arguments}.
Output: {outputBuilder}
Error: {errorBuilder}";
        throw new(error);
    }

    //To work around https://github.com/dotnet/runtime/issues/27128
    static bool DoubleWaitForExit(this Process process)
    {
        // On WSL this starts PowerShell, which takes about 250 ms, and longer when the machine is busy
        var result = process.WaitForExit(5000);
        if (result)
        {
            process.WaitForExit();
        }
        return result;
    }
}
#endif