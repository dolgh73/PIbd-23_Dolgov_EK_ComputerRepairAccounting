using ComputerRepairAccounting.Reports;

namespace ComputerRepairAccounting.Forms;

public partial class RepairChartReportForm : Form
{
    private readonly RepairChartReport _report = null!;

    public RepairChartReportForm() => InitializeComponent();
    public RepairChartReportForm(RepairChartReport report) : this() => _report = report;

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        try
        {
            using var dialog = new SaveFileDialog { Filter = "Документ PDF (*.pdf)|*.pdf", DefaultExt = "pdf",
                AddExtension = true, FileName = $"Ремонты {reportDatePicker.Value:yyyy-MM-dd}.pdf", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            _report.Generate(dialog.FileName, reportDatePicker.Value.Date);
            MessageBox.Show(this, "Отчёт сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.GetBaseException().Message, "Ошибка отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
