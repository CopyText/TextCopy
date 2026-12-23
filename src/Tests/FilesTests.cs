public class FilesTests
{
    string directory = null!;

    [SetUp]
    public void CreateDirectory()
    {
        directory = Path.Combine(Path.GetTempPath(), $"TextCopy {Guid.NewGuid()}");
        Directory.CreateDirectory(directory);
    }

    [TearDown]
    public void DeleteDirectory() =>
        Directory.Delete(directory, true);

    [Test]
    public async Task RoundTrip()
    {
        // These have a meaning in a URI, which is how macOS and Linux store them
        var paths = new[]
            {
                "simple.txt",
                "with space.txt",
                "100% #1 a+b&c.txt",
                "%20.txt",
                "汉语 🅢.txt"
            }
            .Select(CreateFile)
            .Append(directory)
            .ToList();

        ClipboardService.SetText("Before");
        ClipboardService.SetFiles(paths);
        Assert.AreEqual(paths, ClipboardService.GetFiles());

        ClipboardService.SetText("Before");
        await ClipboardService.SetFilesAsync(paths);
        Assert.AreEqual(paths, await ClipboardService.GetFilesAsync());
    }

    [Test]
    public async Task RoundTripInstance()
    {
        var clipboard = new Clipboard();
        string[] paths = [CreateFile("simple.txt")];

        ClipboardService.SetText("Before");
        clipboard.SetFiles(paths);
        Assert.AreEqual(paths, clipboard.GetFiles());

        ClipboardService.SetText("Before");
        await clipboard.SetFilesAsync(paths);
        Assert.AreEqual(paths, await clipboard.GetFilesAsync());
    }

    [Test]
    public void RelativePath()
    {
        // Relative to the current directory, so it has to exist there for WSL
        var name = $"{Guid.NewGuid()}.txt";
        File.WriteAllText(name, "");
        try
        {
            ClipboardService.SetFiles([name]);

            Assert.AreEqual(new[] {Path.GetFullPath(name)}, ClipboardService.GetFiles());
        }
        finally
        {
            File.Delete(name);
        }
    }

    [Test]
    public async Task NoFiles()
    {
        ClipboardService.SetText("Foo");

        Assert.IsEmpty(ClipboardService.GetFiles());
        Assert.IsEmpty(await ClipboardService.GetFilesAsync());
    }

    [Test]
    public void FilesAreNotAnImage()
    {
        ClipboardService.SetFiles([CreateFile("simple.txt")]);

        Assert.IsNull(ClipboardService.GetImage());
    }

    [Test]
    public void InvalidPaths()
    {
        ClipboardService.SetText("Before");

        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetFiles(null!));
        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetFilesAsync(null!));
        Assert.Throws<ArgumentException>(() => ClipboardService.SetFiles([]));
        Assert.Throws<ArgumentException>(() => ClipboardService.SetFilesAsync([]));
        Assert.Throws<ArgumentException>(() => ClipboardService.SetFiles([""]));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public async Task AlreadyCancelled()
    {
        ClipboardService.SetText("Before");
        var token = new CancellationToken(true);
        var path = CreateFile("simple.txt");

        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.SetFilesAsync([path], token));
        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.GetFilesAsync(token));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    string CreateFile(string name)
    {
        var path = Path.Combine(directory, name);
        File.WriteAllText(path, "");
        return path;
    }
}
