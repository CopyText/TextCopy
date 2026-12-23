// ReSharper disable UnusedVariable

class Snippets
{
    static void SetText()
    {
        #region SetText

        ClipboardService.SetText("Text to place in clipboard");

        #endregion

        #region SetTextInstance

        Clipboard clipboard = new();
        clipboard.SetText("Text to place in clipboard");

        #endregion
    }

    static void GetText()
    {
        #region GetText

        var text = ClipboardService.GetText();

        #endregion
    }

    static async Task SetTextAsync() =>
        #region SetTextAsync

        await ClipboardService.SetTextAsync("Text to place in clipboard");

        #endregion

    static async Task GetTextAsync()
    {
        #region GetTextAsync

        var text = await ClipboardService.GetTextAsync();

        #endregion
    }

    static async Task ImageAsync()
    {
        #region ImageAsync

        var png = File.ReadAllBytes("image.png");
        await ClipboardService.SetImageAsync(png);

        // null if the clipboard does not contain an image
        var image = await ClipboardService.GetImageAsync();

        #endregion
    }

    static async Task FilesAsync()
    {
        #region FilesAsync

        await ClipboardService.SetFilesAsync(["report.pdf", "data.csv"]);

        // Full paths. Empty if the clipboard does not contain any files.
        var paths = await ClipboardService.GetFilesAsync();

        #endregion
    }

    static void ClearClipboard() =>
        #region ClearClipboard
        ClipboardService.SetText("");
        #endregion

    static async Task ClearClipboardAsync() =>
        #region ClearClipboardAsync
        await ClipboardService.SetTextAsync("");
        #endregion

    static void BundledXsel()
    {
        #region BundledXsel

        var path = Environment.GetEnvironmentVariable("PATH");
        Environment.SetEnvironmentVariable(
            "PATH",
            $"{path}{Path.PathSeparator}{AppContext.BaseDirectory}");

        #endregion
    }
}
