namespace TableText.Tests;

public sealed class TextTableTests
{
    [Fact]
    public void A_table_without_headers_is_refused() =>
        Assert.Throws<ArgumentException>("headers", () => new TextTable([], []));

    [Fact]
    public void A_row_with_another_number_of_cells_is_refused() =>
        Assert.Throws<ArgumentException>("rows", () => new TextTable(["Name", "Qty"], [["Apples"]]));
}
