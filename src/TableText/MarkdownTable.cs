namespace TableText;

/// <summary>Renders a table as Markdown.</summary>
public static class MarkdownTable
{
    /// <summary>Renders a table with one line for the headers, one for the separators and one for each row.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The lines, separated by a line feed and without one at the end.</returns>
    public static string Render(TextTable table)
    {
        ArgumentNullException.ThrowIfNull(table);
        return string.Join('\n', [Line(table.Headers), Line(table.Headers.Select(static _ => "---")), .. table.Rows.Select(Line)]);
    }

    private static string Line(IEnumerable<string> cells) => $"| {string.Join(" | ", cells.Select(Escape))} |";

    private static string Escape(string cell) =>
        cell.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\r", "\n", StringComparison.Ordinal)
            .Replace("\n", "<br>", StringComparison.Ordinal)
            .Replace("|", "\\|", StringComparison.Ordinal);
}
