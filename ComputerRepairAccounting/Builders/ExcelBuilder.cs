using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using S = DocumentFormat.OpenXml.Spreadsheet;

namespace ComputerRepairAccounting.Builders;

public class ExcelBuilder
{
    private readonly S.SheetData _data = new();
    private readonly S.Columns _columns = new();

    public ExcelBuilder AddHeader(string text) => AddLine([text], 1);
    public ExcelBuilder AddText(string text) => AddLine([text], 0);

    public ExcelBuilder AddTable(string[] headers, IEnumerable<object[]> rows, double[] widths, object[] totals)
    {
        if (headers.Length == 0 || headers.Length > 16384 || widths.Length != headers.Length
            || widths.Any(x => !double.IsFinite(x) || x <= 0 || x > 255) || totals.Length != headers.Length)
            throw new ArgumentException("Некорректные колонки таблицы Excel.");
        var data = rows.Select(row => row.Length == headers.Length ? row
            : throw new ArgumentException("Количество ячеек не совпадает с количеством колонок.")).ToList();
        if (_data.ChildElements.Count + data.Count + 2 > 1048576)
            throw new ArgumentException("Превышено допустимое число строк Excel.");
        _columns.RemoveAllChildren();
        for (var index = 0; index < widths.Length; index++)
            _columns.Append(new S.Column { Min = (uint)index + 1, Max = (uint)index + 1, Width = widths[index], CustomWidth = true });
        AddLine(headers.Cast<object>().ToArray(), 3);
        foreach (var row in data) AddLine(row, 2);
        AddLine(totals, 3);
        return this;
    }

    private ExcelBuilder AddLine(object[] values, uint style)
    {
        var row = new S.Row();
        foreach (var value in values)
        {
            var cell = new S.Cell { StyleIndex = style };
            if (value is byte or short or int or long or float or double or decimal)
            {
                cell.DataType = S.CellValues.Number;
                cell.CellValue = new S.CellValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0");
            }
            else
            {
                cell.DataType = S.CellValues.InlineString;
                cell.InlineString = new S.InlineString(new S.Text(Convert.ToString(value) ?? "") { Space = SpaceProcessingModeValues.Preserve });
            }
            row.Append(cell);
        }
        _data.Append(row);
        return this;
    }

    public void Save(string path)
    {
        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart();
        workbook.Workbook = new S.Workbook();
        var styles = workbook.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet = new S.Stylesheet(
            new S.Fonts(new S.Font(new S.FontSize { Val = 11 }, new S.FontName { Val = "Calibri" }),
                new S.Font(new S.Bold(), new S.FontSize { Val = 11 }, new S.FontName { Val = "Calibri" })) { Count = 2 },
            new S.Fills(new S.Fill(new S.PatternFill { PatternType = S.PatternValues.None }),
                new S.Fill(new S.PatternFill { PatternType = S.PatternValues.Gray125 })) { Count = 2 },
            new S.Borders(new S.Border(), new S.Border(
                new S.LeftBorder { Style = S.BorderStyleValues.Thin }, new S.RightBorder { Style = S.BorderStyleValues.Thin },
                new S.TopBorder { Style = S.BorderStyleValues.Thin }, new S.BottomBorder { Style = S.BorderStyleValues.Thin },
                new S.DiagonalBorder())) { Count = 2 },
            new S.CellStyleFormats(new S.CellFormat()) { Count = 1 },
            new S.CellFormats(Format(0, 0), Format(1, 0), Format(0, 1), Format(1, 1)) { Count = 4 },
            new S.CellStyles(new S.CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }) { Count = 1 });
        var sheet = workbook.AddNewPart<WorksheetPart>();
        sheet.Worksheet = new S.Worksheet((S.Columns)_columns.CloneNode(true), (S.SheetData)_data.CloneNode(true));
        workbook.Workbook.Append(new S.Sheets(new S.Sheet { Id = workbook.GetIdOfPart(sheet), SheetId = 1, Name = "Движение комплектующих" }));
        styles.Stylesheet.Save();
        sheet.Worksheet.Save();
        workbook.Workbook.Save();
    }

    private static S.CellFormat Format(uint font, uint border) => new(
        new S.Alignment { Horizontal = S.HorizontalAlignmentValues.Left, Vertical = S.VerticalAlignmentValues.Center, WrapText = true })
    { FontId = font, BorderId = border, FillId = 0, FormatId = 0, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true };
}
