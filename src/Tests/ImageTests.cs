public class ImageTests
{
    // The colors of the pixels:
    //   red    half transparent blue    transparent
    //   green  almost black             white
    public static byte[] Png { get; } = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAMAAAACCAYAAACddGYaAAAAGklEQVR42mP4z8AAQg0MYPCf4T8jE/N/EAAAbd0KfeZQmXgAAAAASUVORK5CYII=");

    [Test]
    public async Task RoundTrip()
    {
        ClipboardService.SetText("Before");
        ClipboardService.SetImage(Png);
        Assert.AreEqual(Png, ClipboardService.GetImage());

        ClipboardService.SetText("Before");
        await ClipboardService.SetImageAsync(Png);
        Assert.AreEqual(Png, await ClipboardService.GetImageAsync());
    }

    [Test]
    public async Task RoundTripInstance()
    {
        var clipboard = new Clipboard();

        ClipboardService.SetText("Before");
        clipboard.SetImage(Png);
        Assert.AreEqual(Png, clipboard.GetImage());

        ClipboardService.SetText("Before");
        await clipboard.SetImageAsync(Png);
        Assert.AreEqual(Png, await clipboard.GetImageAsync());
    }

    [Test]
    public async Task NoImage()
    {
        ClipboardService.SetText("Foo");

        Assert.IsNull(ClipboardService.GetImage());
        Assert.IsNull(await ClipboardService.GetImageAsync());
    }

    [Test]
    public void ImageIsNotText()
    {
        ClipboardService.SetText("Before");
        ClipboardService.SetImage(Png);

        Assert.That(ClipboardService.GetText(), Is.Null.Or.Empty);
        Assert.IsEmpty(ClipboardService.GetFiles());
    }

    [Test]
    public void NotPng()
    {
        ClipboardService.SetText("Before");

        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetImage(null!));
        Assert.Throws<ArgumentNullException>(() => ClipboardService.SetImageAsync(null!));
        Assert.Throws<ArgumentException>(() => ClipboardService.SetImage([1, 2, 3]));
        Assert.Throws<ArgumentException>(() => ClipboardService.SetImageAsync([1, 2, 3]));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }

    [Test]
    public async Task AlreadyCancelled()
    {
        ClipboardService.SetText("Before");
        var token = new CancellationToken(true);

        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.SetImageAsync(Png, token));
        await Assert.ThrowsAsync<TaskCanceledException>(() => ClipboardService.GetImageAsync(token));

        Assert.AreEqual("Before", ClipboardService.GetText());
    }
}
