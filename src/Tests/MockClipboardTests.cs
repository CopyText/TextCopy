public class MockClipboardTests
{
    [Test]
    public void SetTextCanBeOverridden()
    {
        var clipboard = new RecordingClipboard();

        ((IClipboard) clipboard).SetText("Foo");

        Assert.AreEqual("Foo", clipboard.Text);
    }

    class RecordingClipboard :
        MockClipboard
    {
        public string? Text { get; private set; }

        public override void SetText(string text) =>
            Text = text;
    }
}
