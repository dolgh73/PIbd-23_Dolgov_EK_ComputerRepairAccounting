namespace ComputerRepairAccounting.Forms;

partial class ComponentMovementReportForm
{
    private ComboBox componentsComboBox = null!;
    private DateTimePicker fromDatePicker = null!;
    private DateTimePicker toDatePicker = null!;
    private Button generateButton = null!;
    private Label componentLabel = null!;
    private Label fromLabel = null!;
    private Label toLabel = null!;
    private Label periodLabel = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        componentLabel = new Label { Name = "componentLabel", Text = "Объект отчёта:", AutoSize = true, Location = new Point(20, 24) };
        componentsComboBox = new ComboBox { Name = "componentsComboBox", DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(160, 20), Size = new Size(330, 28) };
        fromLabel = new Label { Name = "fromLabel", Text = "Начало периода:", AutoSize = true, Location = new Point(20, 72) };
        fromDatePicker = new DateTimePicker { Name = "fromDatePicker", Format = DateTimePickerFormat.Short, Location = new Point(160, 68), Width = 180, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
        toLabel = new Label { Name = "toLabel", Text = "Конец периода:", AutoSize = true, Location = new Point(20, 118) };
        toDatePicker = new DateTimePicker { Name = "toDatePicker", Format = DateTimePickerFormat.Short, Location = new Point(160, 114), Width = 180, Value = DateTime.Today };
        periodLabel = new Label { Name = "periodLabel", Text = "Выберите комплектующее и период (обе даты включительно).", AutoSize = true, Location = new Point(20, 160) };
        generateButton = new Button { Name = "generateButton", Text = "Сохранить Excel…", Location = new Point(20, 200), Size = new Size(200, 36) };
        generateButton.Click += GenerateButton_Click;
        Controls.AddRange([componentLabel, componentsComboBox, fromLabel, fromDatePicker, toLabel, toDatePicker, periodLabel, generateButton]);
        Name = "ComponentMovementReportForm";
        Text = "Движение комплектующих — Excel";
        ClientSize = new Size(530, 265);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = generateButton;
        ResumeLayout(false);
        PerformLayout();
    }
}
