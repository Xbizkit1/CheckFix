namespace CheckFix;

partial class ReservationRequestForm
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel = null!;
    private ComboBox categoryFilter = null!;
    private ComboBox locationFilter = null!;
    private ComboBox partComboBox = null!;
    private NumericUpDown quantityControl = null!;
    private ComboBox borrowerComboBox = null!;
    private DateTimePicker pickupPicker = null!;
    private DateTimePicker returnPicker = null!;
    private Button saveButton = null!;
    private Button cancelButton = null!;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); titleLabel = new Label(); categoryFilter = new ComboBox(); locationFilter = new ComboBox(); partComboBox = new ComboBox(); quantityControl = new NumericUpDown(); borrowerComboBox = new ComboBox(); pickupPicker = new DateTimePicker(); returnPicker = new DateTimePicker(); saveButton = new NeumorphicButton(); cancelButton = new NeumorphicButton();
        SuspendLayout();
        titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold); titleLabel.Location = new Point(24, 18); titleLabel.Text = "Request a PC part";
        AddField("Category", categoryFilter, 76); categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        AddField("Storage location", locationFilter, 124); locationFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        AddField("Part", partComboBox, 172); partComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        AddField("Quantity", quantityControl, 220); quantityControl.Minimum = 1; quantityControl.Maximum = 100000;
        AddField("Borrower / builder", borrowerComboBox, 268); borrowerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        AddField("Pickup date", pickupPicker, 316); pickupPicker.Format = DateTimePickerFormat.Short; pickupPicker.Value = DateTime.Today.AddDays(1);
        AddField("Return date", returnPicker, 364); returnPicker.Format = DateTimePickerFormat.Short; returnPicker.Value = DateTime.Today.AddDays(2);
        saveButton.Location = new Point(264, 432); saveButton.Size = new Size(112, 40); saveButton.Text = "Create request"; saveButton.Click += saveButton_Click;
        cancelButton.Location = new Point(386, 432); cancelButton.Size = new Size(100, 40); cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel;
        Controls.Add(titleLabel); Controls.Add(saveButton); Controls.Add(cancelButton); AcceptButton = saveButton; CancelButton = cancelButton;
        AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(232, 237, 245); ClientSize = new Size(520, 500); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; Name = "ReservationRequestForm"; StartPosition = FormStartPosition.CenterParent; Text = "Part reservation | CheckFix";
        ResumeLayout(false); PerformLayout();
    }
    private void AddField(string caption, Control input, int y) { Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(28, y) }); input.Location = new Point(185, y - 5); input.Size = new Size(300, 30); Controls.Add(input); }
}
