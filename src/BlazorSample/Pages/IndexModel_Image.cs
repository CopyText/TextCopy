using System;
using System.Threading.Tasks;

namespace BlazorSample;

public partial class IndexModel
{
    // Three pixels wide and two high
    static byte[] sampleImage = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAMAAAACCAYAAACddGYaAAAAGklEQVR42mP4z8AAQg0MYPCf4T8jE/N/EAAAbd0KfeZQmXgAAAAASUVORK5CYII=");

    public string ImageSource { get; set; }

    public Task CopyImageToClipboard() =>
        Clipboard.SetImageAsync(sampleImage);

    public async Task ReadImageFromClipboard()
    {
        var png = await Clipboard.GetImageAsync();
        ImageSource = png == null ? null : $"data:image/png;base64,{Convert.ToBase64String(png)}";
    }
}
