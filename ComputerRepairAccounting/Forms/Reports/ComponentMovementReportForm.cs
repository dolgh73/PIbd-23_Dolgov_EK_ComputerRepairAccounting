using ComputerRepairAccounting.Interfaces;
using ComputerRepairAccounting.Reports;

namespace ComputerRepairAccounting.Forms;

public partial class ComponentMovementReportForm : Form
{
    private readonly ComponentMovementReport _report = null!;
    private readonly IComponentRepository _components = null!;

    public ComponentMovementReportForm() => InitializeComponent();
    public ComponentMovementReportForm(ComponentMovementReport report, IComponentRepository components) : this()
    {
        _report = report;
        _components = components;
        Load += ComponentMovementReportForm_Load;
    }

    private void ComponentMovementReportForm_Load(object? sender, EventArgs e)
    {
        try
        {
            componentsComboBox.DisplayMember = "Name";
            componentsComboBox.ValueMember = "Id";
            componentsComboBox.DataSource = _components.ReadAll().OrderBy(x => x.Name)
                .Select(x => new { x.Id, Name = $"{x.Name} (код {x.Id})" })
                .Prepend(new { Id = 0, Name = "Все комплектующие" }).ToList();
            componentsComboBox.SelectedIndex = 0;
        }
        catch (Exception error)
        {
            generateButton.Enabled = false;
            MessageBox.Show(this, error.GetBaseException().Message, "Ошибка загрузки комплектующих");
        }
    }

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        try
        {
            if (fromDatePicker.Value.Date > toDatePicker.Value.Date)
                throw new ArgumentException("Начало периода не может быть позже окончания.");
            var id = componentsComboBox.SelectedValue is int selectedId ? selectedId : 0;
            using var dialog = new SaveFileDialog { Filter = "Книга Excel (*.xlsx)|*.xlsx", DefaultExt = "xlsx",
                AddExtension = true, FileName = id == 0 ? "Движение комплектующих.xlsx" : $"Движение комплектующего {id}.xlsx", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            _report.Generate(dialog.FileName, fromDatePicker.Value.Date, toDatePicker.Value.Date, id == 0 ? null : id);
            MessageBox.Show(this, "Отчёт сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.GetBaseException().Message, "Ошибка отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
