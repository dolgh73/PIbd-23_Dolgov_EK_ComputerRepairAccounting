using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace ComputerRepairAccounting.Builders;

public class PdfBuilder
{
    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
        _document.Styles[StyleNames.Normal]!.Font.Size = 11;
        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
        _section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
    }

    public PdfBuilder AddHeader(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Bold = true;
        paragraph.Format.Font.Size = 16;
        paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);
        return this;
    }

    public PdfBuilder AddText(string text)
    {
        _section.AddParagraph(text).Format.SpaceAfter = Unit.FromCentimeter(0.3);
        return this;
    }

    public PdfBuilder AddPieChart(IEnumerable<(string Caption, double Value)> values)
    {
        var data = values.ToList();
        if (data.Any(x => !double.IsFinite(x.Value) || x.Value < 0))
            throw new ArgumentException("Значения диаграммы должны быть неотрицательными.");
        data = data.Where(x => x.Value > 0).ToList();
        if (data.Count == 0) return AddText("За выбранную дату ремонтов нет.");
        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(11);
        var series = chart.SeriesCollection.AddSeries();
        series.Add(data.Select(x => x.Value).ToArray());
        series.HasDataLabel = true;
        series.DataLabel.Type = DataLabelType.Percent;
        var labels = chart.XValues.AddXSeries();
        labels.Add(data.Select((_, index) => (index + 1).ToString()).ToArray());
        chart.BottomArea.AddLegend();
        for (var i = 0; i < data.Count; i++) AddText($"{i + 1}. {data[i].Caption}. Количество ремонтов: {data[i].Value:0}.");
        return this;
    }

    public void Save(string path)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(path);
        renderer.PdfDocument.Dispose();
    }
}
