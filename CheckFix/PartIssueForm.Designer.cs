#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace CheckFix
{
    partial class PartIssueForm
    {
        private IContainer components = null;
        private Label titleLabel = null;
        private ComboBox borrowerComboBox = null;
        private DateTimePicker dueDatePicker = null;
        private ComboBox conditionComboBox = null;
        private Button saveButton = null;
        private Button cancelButton = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new Container(); titleLabel = new Label(); borrowerComboBox = new ComboBox(); dueDatePicker = new DateTimePicker(); conditionComboBox = new ComboBox(); saveButton = new NeumorphicButton(); cancelButton = new NeumorphicButton();
            SuspendLayout(); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(232,237,245); ClientSize = new Size(540,330); StartPosition = FormStartPosition.CenterParent; Text = "Issue PC part | CheckFix"; Font = new Font("Segoe UI",9F);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI",18F,FontStyle.Bold); titleLabel.Location = new Point(24,20); titleLabel.Text = "Issue part to a borrower";
            Controls.Add(new Label { Text = "Eligible borrower", AutoSize = true, Location = new Point(26,88) }); borrowerComboBox.DropDownStyle = ComboBoxStyle.DropDownList; borrowerComboBox.Location = new Point(190,84); borrowerComboBox.Size = new Size(310,30);
            Controls.Add(new Label { Text = "Due date", AutoSize = true, Location = new Point(26,140) }); dueDatePicker.Format = DateTimePickerFormat.Short; dueDatePicker.Location = new Point(190,136); dueDatePicker.Size = new Size(310,28);
            Controls.Add(new Label { Text = "Checkout condition", AutoSize = true, Location = new Point(26,192) }); conditionComboBox.DropDownStyle = ComboBoxStyle.DropDownList; conditionComboBox.Items.AddRange(new object[] { "New", "Good", "Fair", "Damaged / inspection required" }); conditionComboBox.SelectedIndex = 1; conditionComboBox.Location = new Point(190,188); conditionComboBox.Size = new Size(310,30);
            saveButton.Location = new Point(276,260); saveButton.Size = new Size(112,38); saveButton.Text = "Confirm issue"; saveButton.DialogResult = DialogResult.OK; saveButton.Click += new System.EventHandler(saveButton_Click);
            cancelButton.Location = new Point(402,260); cancelButton.Size = new Size(98,38); cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { titleLabel, borrowerComboBox, dueDatePicker, conditionComboBox, saveButton, cancelButton }); AcceptButton = saveButton; CancelButton = cancelButton; ResumeLayout(false); PerformLayout();
        }
    }
}
