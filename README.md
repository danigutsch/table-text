# table-text

Turns a table of text into Markdown.

```csharp
var table = new TextTable(["Name", "Qty"], [["Apples", "3"]]);
Console.WriteLine(MarkdownTable.Render(table));
```

```text
| Name | Qty |
| --- | --- |
| Apples | 3 |
```

## Getting started

Install the .NET SDK that `global.json` names.

```bash
dotnet build
dotnet test
```

## Public API

| Member | Purpose |
| --- | --- |
| `TextTable` | A table: its headers and rows. |
| `MarkdownTable.Render` | Renders a table as Markdown. |
| `CsvTable.Render` | Renders a table as CSV. |

## Contributing

Changes land through pull requests against `main`. Give each behavior a test.
