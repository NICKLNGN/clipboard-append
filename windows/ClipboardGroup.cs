namespace ClipboardAppend;

internal sealed record ClipboardGroup(string? Text, string[] Files)
{
    internal static ClipboardGroup Join(ClipboardGroup previous, ClipboardGroup copied)
    {
        if (copied.Files.Length > 0)
        {
            // Use exact paths so files in case-sensitive directories remain distinct.
            return new(null, previous.Files.Concat(copied.Files).Distinct(StringComparer.Ordinal).ToArray());
        }

        string text = copied.Text ?? "";
        return new(string.IsNullOrEmpty(previous.Text)
            ? text
            : previous.Text.TrimEnd() + text.TrimStart(), []);
    }
}
