sealed class TempFile :
    IDisposable
{
    public string Path { get; } = System.IO.Path.GetTempFileName();

    // For use in a bash command
    public string Quoted => BashRunner.Quote(Path);

    public void Dispose() =>
        File.Delete(Path);
}
