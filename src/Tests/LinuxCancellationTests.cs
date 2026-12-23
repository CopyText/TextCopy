#if NET
[Platform("Linux")]
public class LinuxCancellationTests
{
    [Test]
    public async Task CancelDoesNotEmptyTheClipboard()
    {
        for (var i = 0; i < 20; i++)
        {
            ClipboardService.SetText("Before");

            using var source = new CancellationTokenSource();
            var task = ClipboardService.SetTextAsync("After", source.Token);
            await Task.Delay(i % 5);
            source.Cancel();
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
            }

            // Time for a process that was not stopped to change the clipboard
            await Task.Delay(100);
            Assert.That(ClipboardService.GetText(), Is.EqualTo("Before").Or.EqualTo("After"));
        }
    }
}
#endif
