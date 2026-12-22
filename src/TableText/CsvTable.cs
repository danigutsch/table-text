namespace TableText;

/// <summary>Renders a table as CSV.</summary>
public static class CsvTable
{
    /// <summary>Renders a table with one line for the headers and one for each row.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The lines, separated by a line feed and without one at the end.</returns>
    public static string Render(TextTable table)
    {
        ArgumentNullException.ThrowIfNull(table);
        return string.Join('\n', [Line(table.Headers), .. table.Rows.Select(Line)]);
    }

    private static string Line(IEnumerable<string> cells) => string.Join(',', cells.Select(Quote));

    private static string Quote(string cell)
    {
        if (cell.IndexOfAny([',', '"', '\n', '\r']) < 0)
        {
            return cell;
        }

        return $"\"{cell.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
    }
}
