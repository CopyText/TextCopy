# <img src="/src/icon.png" height="30px"> TextCopy

[![Build status](https://github.com/CopyText/TextCopy/actions/workflows/build.yml/badge.svg)](https://github.com/CopyText/TextCopy/actions/workflows/build.yml)
[![NuGet Status](https://img.shields.io/nuget/v/TextCopy.svg)](https://www.nuget.org/packages/TextCopy/)

A cross platform package to copy text, images, and files to and from the clipboard.

**See [Milestones](../../milestones?state=closed) for release notes.**


## NuGet package

https://nuget.org/packages/TextCopy/


## Usage


### SetTextAsync

<!-- snippet: SetTextAsync -->
<a id='snippet-SetTextAsync'></a>
```cs
await ClipboardService.SetTextAsync("Text to place in clipboard");
```
<sup><a href='/src/Tests/Snippets.cs#L31-L35' title='Snippet source file'>snippet source</a> | <a href='#snippet-SetTextAsync' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### SetText

<!-- snippet: SetText -->
<a id='snippet-SetText'></a>
```cs
ClipboardService.SetText("Text to place in clipboard");
```
<sup><a href='/src/Tests/Snippets.cs#L7-L11' title='Snippet source file'>snippet source</a> | <a href='#snippet-SetText' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetTextAsync

<!-- snippet: GetTextAsync -->
<a id='snippet-GetTextAsync'></a>
```cs
var text = await ClipboardService.GetTextAsync();
```
<sup><a href='/src/Tests/Snippets.cs#L39-L43' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetTextAsync' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetText

<!-- snippet: GetText -->
<a id='snippet-GetText'></a>
```cs
var text = ClipboardService.GetText();
```
<sup><a href='/src/Tests/Snippets.cs#L23-L27' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetText' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Images

<!-- snippet: ImageAsync -->
<a id='snippet-ImageAsync'></a>
```cs
var png = File.ReadAllBytes("image.png");
await ClipboardService.SetImageAsync(png);

// null if the clipboard does not contain an image
var image = await ClipboardService.GetImageAsync();
```
<sup><a href='/src/Tests/Snippets.cs#L48-L56' title='Snippet source file'>snippet source</a> | <a href='#snippet-ImageAsync' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Images are the contents of a PNG file. When another app has copied an image in a different format, it is converted to PNG on Windows, WSL, and macOS.

There are also `SetImage` and `GetImage`.


### Files

<!-- snippet: FilesAsync -->
<a id='snippet-FilesAsync'></a>
```cs
await ClipboardService.SetFilesAsync(["report.pdf", "data.csv"]);

// Full paths. Empty if the clipboard does not contain any files.
var paths = await ClipboardService.GetFilesAsync();
```
<sup><a href='/src/Tests/Snippets.cs#L61-L68' title='Snippet source file'>snippet source</a> | <a href='#snippet-FilesAsync' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

This is the same as copying files in a file manager. The clipboard contains the paths, not the contents, so the files have to exist when they are pasted.

There are also `SetFiles` and `GetFiles`.


## Clearing The Clipboard

<!-- snippet: ClearClipboard -->
<a id='snippet-ClearClipboard'></a>
```cs
ClipboardService.SetText("");
```
<sup><a href='/src/Tests/Snippets.cs#L72-L74' title='Snippet source file'>snippet source</a> | <a href='#snippet-ClearClipboard' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

<!-- snippet: ClearClipboardAsync -->
<a id='snippet-ClearClipboardAsync'></a>
```cs
await ClipboardService.SetTextAsync("");
```
<sup><a href='/src/Tests/Snippets.cs#L77-L79' title='Snippet source file'>snippet source</a> | <a href='#snippet-ClearClipboardAsync' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## Instance API

In addition to the above static API, there is an instance API exposed:

<!-- snippet: SetTextInstance -->
<a id='snippet-SetTextInstance'></a>
```cs
Clipboard clipboard = new();
clipboard.SetText("Text to place in clipboard");
```
<sup><a href='/src/Tests/Snippets.cs#L13-L18' title='Snippet source file'>snippet source</a> | <a href='#snippet-SetTextInstance' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Dependency Injection

An instance of `Clipboard` can be injected into `IServiceCollection`:

<!-- snippet: InjectClipboard -->
<a id='snippet-InjectClipboard'></a>
```cs
serviceCollection.InjectClipboard();
```
<sup><a href='/src/BlazorSample/Program.cs#L9-L11' title='Snippet source file'>snippet source</a> | <a href='#snippet-InjectClipboard' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

The instance should be injected by using `IClipboard`.

There is also a `InjectMockClipboard` that injects an instance of `MockClipboard` with all methods stubbed out.


## Supported on

 * .NET Framework 4.6.2 and up, on Windows
 * .NET 10 and up, on Windows, macOS, Linux, and WSL
 * Blazor WebAssembly 10.0 and up

The package also targets .NET Standard 2.0 and 2.1, so it can be used from older versions of .NET and from Mono, but those are not tested. Blazor WebAssembly does not work on older versions.

|                    | Text        | Images       | Files        |
|--------------------|-------------|--------------|--------------|
| Windows            | Yes         | Yes          | Yes          |
| macOS              | Yes         | Yes          | Yes          |
| Linux              | Needs xsel  | Needs xclip  | Needs xclip  |
| WSL                | Yes         | Yes          | Yes          |
| Blazor WebAssembly | Async only  | Async only   | No           |

On Blazor WebAssembly, the methods of an injected `IClipboard` that are not supported throw a `NotSupportedException`. The static `ClipboardService`, and the `Clipboard` class that wraps it, throw a `TypeInitializationException` on any platform that is not supported.

Anything that is not supported is also marked with [UnsupportedOSPlatform](https://learn.microsoft.com/dotnet/api/system.runtime.versioning.unsupportedosplatformattribute), so a project that targets that platform gets the [CA1416](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1416) warning when it is compiled. For example, a Blazor WebAssembly project gets a warning for calling `GetFilesAsync` or `GetText`.


## Blazor WebAssembly

Due to the dependency on `JSInterop` the static `ClipboardService` is not supported on Blazor.

Instead inject an `IClipboard`:

<!-- snippet: BlazorStartup -->
<a id='snippet-BlazorStartup'></a>
```cs
var builder = WebAssemblyHostBuilder.CreateDefault();
var serviceCollection = builder.Services;
serviceCollection.InjectClipboard();
builder.RootComponents.Add<App>("app");
```
<sup><a href='/src/BlazorSample/Program.cs#L6-L13' title='Snippet source file'>snippet source</a> | <a href='#snippet-BlazorStartup' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Then consume it:

<!-- snippet: Inject -->
<a id='snippet-Inject'></a>
```cs
public partial class IndexModel :
    ComponentBase
{
    [Inject]
    public IClipboard Clipboard { get; set; }

    public string Content { get; set; }

    public Task CopyTextToClipboard() =>
        Clipboard.SetTextAsync(Content);

    public async Task ReadTextFromClipboard() =>
        Content = await Clipboard.GetTextAsync();
}
```
<sup><a href='/src/BlazorSample/Pages/IndexModel.cs#L9-L24' title='Snippet source file'>snippet source</a> | <a href='#snippet-Inject' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Use the async methods. The browser clipboard is asynchronous, so the others, for example `GetText` and `SetText`, throw a `NotSupportedException`. So do the methods for files, since a browser does not give a page access to file paths.

Blazor support requires the browser APIs [clipboard.readText](https://caniuse.com/#feat=mdn-api_clipboard_readtext) and [clipboard.writeText](https://caniuse.com/#feat=mdn-api_clipboard_writetext). Images require [clipboard.read](https://caniuse.com/#feat=mdn-api_clipboard_read) and [clipboard.write](https://caniuse.com/#feat=mdn-api_clipboard_write).

Images also use a small JavaScript module, which is loaded from a `data:` URL. If the app has a [Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP), its `script-src` has to allow `data:`.

Browsers only expose those APIs in a [secure context](https://developer.mozilla.org/en-US/docs/Web/Security/Secure_Contexts), so the app must be served over HTTPS. `localhost` also counts as secure, so an app that is published to a plain HTTP site can fail with a `JSException` even though it works in development.


## ASP.NET and Blazor Server

TextCopy uses the clipboard of the machine the code runs on. In server-side code, for example ASP.NET or Blazor Server, that is the web server and not the computer of the visitor. It can appear to work in development, since the server and the browser are then on the same machine.

To use the clipboard of the visitor, call the browser API from JavaScript:

```js
await navigator.clipboard.writeText("Text to place in clipboard");
```

As with Blazor WebAssembly, this requires a secure context.


## Linux

Linux uses [xsel](https://github.com/kfish/xsel) for text. It does not support anything else, so images and files use [xclip](https://github.com/astrand/xclip). Each only needs to be installed if it is used. For example, on Debian or Ubuntu:

```
sudo apt-get install xsel xclip
```

Both also need a running X server. Containers and build agents usually do not have one, in which case they fail with `Can't open display`.

Files are placed on the clipboard as a `text/uri-list`. Some file managers only paste files that are in their own format.

WSL uses the Windows clipboard, through PowerShell, so it does not need either of them. It converts file paths between Linux and Windows, which requires the files to exist.


### Bundling xsel

To ship xsel with an app, instead of having it installed, place the xsel binary in the app directory and add that directory to `PATH` at startup:

<!-- snippet: BundledXsel -->
<a id='snippet-BundledXsel'></a>
```cs
var path = Environment.GetEnvironmentVariable("PATH");
Environment.SetEnvironmentVariable(
    "PATH",
    $"{path}{Path.PathSeparator}{AppContext.BaseDirectory}");
```
<sup><a href='/src/Tests/Snippets.cs#L83-L90' title='Snippet source file'>snippet source</a> | <a href='#snippet-BundledXsel' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

This only changes `PATH` for the current process and the processes it starts. The app directory is added last, so an installed xsel is used in preference to the bundled one.

The bundled file must be executable (`chmod +x xsel`), and the X11 libraries that xsel depends on still need to be installed.


## Icon

[Clone](https://thenounproject.com/term/Clone/207435/) designed by [Wes Breazell](https://thenounproject.com/wes13/) from [The Noun Project](https://thenounproject.com).
