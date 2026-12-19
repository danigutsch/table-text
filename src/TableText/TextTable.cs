namespace TableText;

/// <summary>A table of text. Every row has one cell for each header.</summary>
public sealed class TextTable
{
    /// <summary>Creates a table.</summary>
    /// <param name="headers">The column headers; at least one.</param>
    /// <param name="rows">The rows, each with as many cells as there are headers.</param>
    /// <exception cref="ArgumentException">There is no header, or a row has another number of cells.</exception>
    public TextTable(IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(rows);
        if (headers.Count == 0)
        {
            throw new ArgumentException("A table needs at least one header.", nameof(headers));
        }

        if (rows.Any(row => row.Count != headers.Count))
        {
            throw new ArgumentException("Every row needs one cell for each header.", nameof(rows));
        }

        Headers = headers;
        Rows = rows;
    }

    /// <summary>Gets the column headers.</summary>
    public IReadOnlyList<string> Headers { get; }

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }
}
