// xsel only supports text, so images and files use xclip.
// These are passed to bash in double quotes, so they cannot contain any.
static class XclipCommands
{
    // xclip leaves a process running to supply the data to other apps. That process must not inherit
    // the output streams, since waiting for bash also waits for those to close.
    public static string Write(string type, TempFile input, TempFile error) =>
        $"xclip -selection clipboard -t {type} -i < {input.Quoted} > /dev/null 2> {error.Quoted}; code=$?; cat {error.Quoted} >&2; exit $code";

    // The output is empty when the clipboard does not have the type. xclip treats that as an error, and
    // the message depends on its version.
    public static string Read(string type, TempFile output, TempFile error) =>
        $"xclip -selection clipboard -t {type} -o > {output.Quoted} 2> {error.Quoted} || {{ code=$?; grep -q -e 'not available' -e 'cannot convert' -e 'no owner' {error.Quoted} || {{ cat {error.Quoted} >&2; exit $code; }}; }}";
}
