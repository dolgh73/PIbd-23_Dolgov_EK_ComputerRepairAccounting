using ComputerRepairAccounting.Entities.Enums;
using ComputerRepairAccounting.Reports;

namespace ComputerRepairAccounting.Forms;

public partial class DirectoryReportForm : Form
{
    private readonly DirectoryReport _report = null!;

    public DirectoryReportForm() => InitializeComponent();
    public DirectoryReportForm(DirectoryReport report) : this() => _report = report;

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        try
        {
            var selection = DirectorySelection.None;
            if (mastersCheckBox.Checked) selection |= DirectorySelection.Masters;
            if (componentsCheckBox.Checked) selection |= DirectorySelection.Components;
            if (warehousesCheckBox.Checked) selection |= DirectorySelection.Warehouses;
            if (selection == DirectorySelection.None) throw new ArgumentException("Выберите хотя бы один справочник.");
            using var dialog = new SaveFileDialog { Filter = "Документ Word (*.docx)|*.docx", DefaultExt = "docx",
                AddExtension = true, FileName = "Справочники.docx", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            _report.Generate(dialog.FileName, selection);
            MessageBox.Show(this, "Отчёт сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.GetBaseException().Message, "Ошибка отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
