namespace ComputerRepairAccounting.Forms;

partial class DirectoryReportForm
{
    private CheckBox mastersCheckBox = null!;
    private CheckBox componentsCheckBox = null!;
    private CheckBox warehousesCheckBox = null!;
    private Button generateButton = null!;
    private Label selectionLabel = null!;

    private void InitializeComponent()
    {
        SuspendLayout();
        selectionLabel = new Label { Name = "selectionLabel", Text = "Выберите справочники для выгрузки в Word:", AutoSize = true, Location = new Point(20, 20) };
        mastersCheckBox = new CheckBox { Name = "mastersCheckBox", Text = "Мастера", Checked = true, AutoSize = true, Location = new Point(20, 55) };
        componentsCheckBox = new CheckBox { Name = "componentsCheckBox", Text = "Комплектующие", Checked = true, AutoSize = true, Location = new Point(20, 90) };
        warehousesCheckBox = new CheckBox { Name = "warehousesCheckBox", Text = "Склады", Checked = true, AutoSize = true, Location = new Point(20, 125) };
        generateButton = new Button { Name = "generateButton", Text = "Сохранить Word…", Location = new Point(20, 175), Size = new Size(200, 36) };
        generateButton.Click += GenerateButton_Click;
        Controls.AddRange([selectionLabel, mastersCheckBox, componentsCheckBox, warehousesCheckBox, generateButton]);
        Name = "DirectoryReportForm";
        Text = "Справочники — Word";
        ClientSize = new Size(510, 240);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = generateButton;
        ResumeLayout(false);
        PerformLayout();
    }
}
