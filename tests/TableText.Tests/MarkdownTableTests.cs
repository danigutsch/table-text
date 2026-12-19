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
}
