namespace TableText.Tests;

public sealed class CsvTableTests
{
    [Fact]
    public void The_first_line_holds_the_headers_and_each_further_line_holds_one_row()
    {
        var table = new TextTable(["Name", "Qty"], [["Apples", "3"], ["Pears", "5"]]);

        Assert.Equal("Name,Qty\nApples,3\nPears,5", CsvTable.Render(table));
    }

    [Fact]
    public void A_plain_cell_is_left_unquoted()
    {
        var table = new TextTable(["Name"], [["Apples"]]);

        Assert.Equal("Name\nApples", CsvTable.Render(table));
    }

    [Fact]
    public void A_cell_with_a_comma_is_quoted()
    {
        var table = new TextTable(["Name"], [["Apples, red"]]);

        Assert.Equal("Name\n\"Apples, red\"", CsvTable.Render(table));
    }

    [Fact]
    public void A_header_with_a_comma_is_quoted()
    {
        var table = new TextTable(["first,last"], [["value"]]);

        Assert.Equal("\"first,last\"\nvalue", CsvTable.Render(table));
    }

    [Fact]
    public void A_cell_with_a_quote_is_quoted_and_the_quote_is_doubled()
    {
        var table = new TextTable(["Word"], [["say \"hi\""]]);

        Assert.Equal("Word\n\"say \"\"hi\"\"\"", CsvTable.Render(table));
    }

    [Fact]
    public void A_cell_with_a_line_break_is_quoted()
    {
        var table = new TextTable(["Note"], [["line one\nline two"], ["line three\rline four"]]);

        Assert.Equal("Note\n\"line one\nline two\"\n\"line three\rline four\"", CsvTable.Render(table));
    }

    [Fact]
    public void A_null_table_is_refused() =>
        Assert.Throws<ArgumentNullException>(() => CsvTable.Render(null!));

    [Fact]
    public void The_public_api_table_in_the_readme_lists_the_new_member()
    {
        var readme = ReadReadme();
        var index = readme.IndexOf("## Public API", StringComparison.Ordinal);

        Assert.True(index >= 0, "README.md has no Public API section.");
        Assert.Contains("`CsvTable.Render`", readme[index..], StringComparison.Ordinal);
    }

    private static string ReadReadme()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "README.md")))
        {
            directory = directory.Parent;
        }

        Assert.True(directory is not null, "Could not find README.md above the test assembly.");
        return File.ReadAllText(Path.Combine(directory.FullName, "README.md"));
    }
}
