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
                .Select(x => new { x.Id, Name = $"{x.Name} (код {x.Id})" }).ToList();
            componentsComboBox.SelectedIndex = -1;
            generateButton.Enabled = componentsComboBox.Items.Count > 0;
            if (componentsComboBox.Items.Count == 0)
                MessageBox.Show(this, "Сначала добавьте комплектующее в справочник.", "Нет объектов для отчёта");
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
            if (componentsComboBox.SelectedValue is not int id || id <= 0) throw new ArgumentException("Выберите комплектующее.");
            using var dialog = new SaveFileDialog { Filter = "Книга Excel (*.xlsx)|*.xlsx", DefaultExt = "xlsx",
                AddExtension = true, FileName = $"Движение комплектующего {id}.xlsx", OverwritePrompt = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            _report.Generate(dialog.FileName, fromDatePicker.Value.Date, toDatePicker.Value.Date, id);
            MessageBox.Show(this, "Отчёт сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.GetBaseException().Message, "Ошибка отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
