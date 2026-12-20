using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace ComputerRepairAccounting.Builders;

public class WordBuilder
{
    private readonly W.Body _body = new();

    public WordBuilder AddHeader(string text)
    {
        _body.Append(new W.Paragraph(new W.ParagraphProperties(new W.KeepNext()),
            new W.Run(new W.RunProperties(new W.Bold(), new W.FontSize { Val = "28" }), new W.Text(text))));
        return this;
    }

    public WordBuilder AddText(string text)
    {
        _body.Append(new W.Paragraph(new W.Run(new W.Text(text) { Space = SpaceProcessingModeValues.Preserve })));
        return this;
    }

    public WordBuilder AddTable(string[] headers, IEnumerable<string[]> rows, int[] widths)
    {
        if (headers.Length == 0 || widths.Length != headers.Length || widths.Any(x => x <= 0) || widths.Sum() > 9600)
            throw new ArgumentException("Укажите ширину каждой колонки в пределах страницы.");
        var data = rows.Select(row => row.Length == headers.Length ? row
            : throw new ArgumentException("Количество ячеек не совпадает с количеством колонок.")).ToList();
        var table = new W.Table();
        table.Append(new W.TableProperties(
            new W.TableWidth { Type = W.TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
            new W.TableBorders(
                new W.TopBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.LeftBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.BottomBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.RightBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.InsideHorizontalBorder { Val = W.BorderValues.Single, Size = 4 },
                new W.InsideVerticalBorder { Val = W.BorderValues.Single, Size = 4 }),
            new W.TableLayout { Type = W.TableLayoutValues.Fixed }));
        table.Append(new W.TableGrid(widths.Select(width => new W.GridColumn { Width = width.ToString() })));
        foreach (var values in new[] { headers }.Concat(data))
        {
            var row = new W.TableRow();
            foreach (var cell in values.Select((value, index) => new W.TableCell(
                new W.TableCellProperties(new W.TableCellWidth { Type = W.TableWidthUnitValues.Dxa, Width = widths[index].ToString() }),
                new W.Paragraph(new W.Run(new W.Text(value) { Space = SpaceProcessingModeValues.Preserve })))))
                row.Append(cell);
            table.Append(row);
        }
        var header = table.Elements<W.TableRow>().First();
        header.PrependChild(new W.TableRowProperties(new W.TableHeader()));
        foreach (var run in header.Descendants<W.Run>()) run.PrependChild(new W.RunProperties(new W.Bold()));
        foreach (var row in table.Elements<W.TableRow>().Skip(1)) row.PrependChild(new W.TableRowProperties(new W.CantSplit()));
        _body.Append(table);
        if (data.Count == 0) AddText("Записей нет.");
        return this;
    }

    public void Save(string path)
    {
        using var document = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        var part = document.AddMainDocumentPart();
        var body = (W.Body)_body.CloneNode(true);
        body.Append(new W.SectionProperties(
            new W.PageSize { Width = 11906, Height = 16838 },
            new W.PageMargin { Top = 1134, Bottom = 1134, Left = 1134, Right = 1134 }));
        part.Document = new W.Document(body);
        part.Document.Save();
    }
}
