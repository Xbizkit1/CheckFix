#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace CheckFix
{
    partial class PartEntryForm
    {
        private IContainer components = null;
        private Label titleLabel = null;
        private TextBox partSkuTextBox = null;
        private TextBox partNameTextBox = null;
        private TextBox descriptionTextBox = null;
        private ComboBox categoryComboBox = null;
        private TextBox brandTextBox = null;
        private TextBox modelTextBox = null;
        private TextBox serialTextBox = null;
        private DateTimePicker purchaseDatePicker = null;
        private NumericUpDown costControl = null;
        private TextBox warrantyTextBox = null;
        private TextBox locationTextBox = null;
        private ComboBox conditionComboBox = null;
        private ComboBox statusComboBox = null;
        private NumericUpDown quantityControl = null;
        private TextBox photoPathTextBox = null;
        private Button browsePhotoButton = null;
        private Button saveButton = null;
        private Button cancelButton = null;

        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new Container(); titleLabel = new Label(); partSkuTextBox = new TextBox(); partNameTextBox = new TextBox(); descriptionTextBox = new TextBox(); categoryComboBox = new ComboBox(); brandTextBox = new TextBox(); modelTextBox = new TextBox(); serialTextBox = new TextBox(); purchaseDatePicker = new DateTimePicker(); costControl = new NumericUpDown(); warrantyTextBox = new TextBox(); locationTextBox = new TextBox(); conditionComboBox = new ComboBox(); statusComboBox = new ComboBox(); quantityControl = new NumericUpDown(); photoPathTextBox = new TextBox(); browsePhotoButton = new NeumorphicButton(); saveButton = new NeumorphicButton(); cancelButton = new NeumorphicButton();
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(232,237,245); ClientSize = new Size(710,750); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; StartPosition = FormStartPosition.CenterParent; Text = "Add PC part | CheckFix"; Font = new Font("Segoe UI",9F);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI",18F,FontStyle.Bold); titleLabel.ForeColor = Color.FromArgb(42,57,78); titleLabel.Location = new Point(24,18); titleLabel.Text = "PC component details";
            AddField("Part SKU", partSkuTextBox, 70);
            AddField("Part name", partNameTextBox, 108);
            AddField("Description", descriptionTextBox, 146); descriptionTextBox.Multiline = true; descriptionTextBox.Height = 44;
            AddField("Category", categoryComboBox, 202); categoryComboBox.DropDownStyle = ComboBoxStyle.DropDown;
            AddField("Brand", brandTextBox, 240);
            AddField("Model", modelTextBox, 278);
            AddField("Serial number", serialTextBox, 316);
            AddField("Purchase date", purchaseDatePicker, 354); purchaseDatePicker.Format = DateTimePickerFormat.Short;
            AddField("Purchase cost", costControl, 392); costControl.DecimalPlaces = 2; costControl.Maximum = 100000000; costControl.ThousandsSeparator = true;
            AddField("Warranty expiry", warrantyTextBox, 430); warrantyTextBox.PlaceholderText = "Date, Lifetime, or None";
            AddField("Storage location", locationTextBox, 468); locationTextBox.PlaceholderText = "For example: Repair bench";
            AddField("Condition", conditionComboBox, 506); conditionComboBox.DropDownStyle = ComboBoxStyle.DropDownList; conditionComboBox.Items.AddRange(new object[] { "New", "Sealed", "Good", "Fair", "Damaged", "Needs Inspection" }); conditionComboBox.SelectedIndex = 0;
            AddField("Status", statusComboBox, 544); statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList; statusComboBox.Items.AddRange(new object[] { "Available", "Reserved", "Checked Out", "Under Maintenance", "Lost", "Retired" }); statusComboBox.SelectedIndex = 0;
            AddField("Quantity", quantityControl, 582); quantityControl.Minimum = 0; quantityControl.Maximum = 100000;
            AddField("Optional photo path", photoPathTextBox, 620); photoPathTextBox.Width = 390;
            browsePhotoButton.Location = new Point(570,616); browsePhotoButton.Size = new Size(100,30); browsePhotoButton.Text = "Browse…"; browsePhotoButton.Click += browsePhotoButton_Click;
            saveButton.Location = new Point(448,680); saveButton.Size = new Size(112,40); saveButton.Text = "Save part"; saveButton.Click += saveButton_Click;
            cancelButton.Location = new Point(572,680); cancelButton.Size = new Size(98,40); cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { titleLabel, browsePhotoButton, saveButton, cancelButton });
            AcceptButton = saveButton; CancelButton = cancelButton; ResumeLayout(false); PerformLayout();
        }
        private void AddField(string caption, Control input, int y)
        {
            Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(26,y+3) });
            input.Location = new Point(180,y-3); input.Size = new Size(490,28); Controls.Add(input);
        }
    }
}
