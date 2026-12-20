namespace ComputerRepairAccounting.Forms;

partial class RepairChartReportForm
{
    private DateTimePicker reportDatePicker = null!;
    private Label dateLabel = null!;
    private Label descriptionLabel = null!;
    private Button generateButton = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        descriptionLabel = new Label { Name = "descriptionLabel", Text = "Количество ремонтов по мастерам за выбранный день.", AutoSize = true, Location = new Point(20, 20) };
        dateLabel = new Label { Name = "dateLabel", Text = "Дата:", AutoSize = true, Location = new Point(20, 70) };
        reportDatePicker = new DateTimePicker { Name = "reportDatePicker", Format = DateTimePickerFormat.Short, Location = new Point(110, 66), Width = 180, Value = DateTime.Today };
        generateButton = new Button { Name = "generateButton", Text = "Сохранить PDF…", Location = new Point(20, 120), Size = new Size(200, 36) };
        generateButton.Click += GenerateButton_Click;
        Controls.AddRange([descriptionLabel, dateLabel, reportDatePicker, generateButton]);
        Name = "RepairChartReportForm";
        Text = "Ремонты по мастерам — PDF";
        ClientSize = new Size(530, 190);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = generateButton;
        ResumeLayout(false);
        PerformLayout();
    }
}
