namespace TableText.Tests;

public sealed class MarkdownTableTests
{
    [Fact]
    public void A_table_has_a_header_line_a_separator_line_and_a_line_for_each_row()
    {
        var table = new TextTable(["Name", "Qty"], [["Apples", "3"], ["Pears", "5"]]);

        Assert.Equal("| Name | Qty |\n| --- | --- |\n| Apples | 3 |\n| Pears | 5 |", MarkdownTable.Render(table));
    }

    [Fact]
    public void A_pipe_in_a_cell_does_not_start_a_new_column()
    {
        var table = new TextTable(["Command"], [["a | b"]]);

        Assert.Equal("| Command |\n| --- |\n| a \\| b |", MarkdownTable.Render(table));
    }

    [Fact]
    public void A_line_break_in_a_cell_is_rendered_as_a_br()
    {
        var table = new TextTable(["Cell"], [["a\nb"]]);

        Assert.Equal("| Cell |\n| --- |\n| a<br>b |", MarkdownTable.Render(table));
    }

    [Theory]
    [InlineData("a\r\nb")]
    [InlineData("a\rb")]
    public void A_line_break_with_crlf_or_a_lone_cr_is_rendered_as_a_br(string cell)
    {
        var table = new TextTable(["Cell"], [[cell]]);

        Assert.Equal("| Cell |\n| --- |\n| a<br>b |", MarkdownTable.Render(table));
    }

    [Fact]
    public void Every_line_break_in_a_cell_is_rendered_as_a_br()
    {
        var table = new TextTable(["Cell"], [["a\nb\nc"]]);

        Assert.Equal("| Cell |\n| --- |\n| a<br>b<br>c |", MarkdownTable.Render(table));
    }

    [Fact]
    public void A_cell_with_a_pipe_and_a_line_break_escapes_both()
    {
        var table = new TextTable(["Cell"], [["a|b\nc"]]);

        Assert.Equal("| Cell |\n| --- |\n| a\\|b<br>c |", MarkdownTable.Render(table));
    }
}
