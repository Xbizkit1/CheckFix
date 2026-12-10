#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace CheckFix
{
    partial class TeamMemberEntryForm
    {
        private IContainer components = null;
        private Label titleLabel = null;
        private TextBox idTextBox = null;
        private TextBox fullNameTextBox = null;
        private ComboBox departmentComboBox = null;
        private TextBox emailTextBox = null;
        private TextBox phoneTextBox = null;
        private NumericUpDown limitControl = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            titleLabel = new Label();
            idTextBox = new TextBox();
            fullNameTextBox = new TextBox();
            departmentComboBox = new ComboBox();
            emailTextBox = new TextBox();
            phoneTextBox = new TextBox();
            limitControl = new NumericUpDown();
            saveButton = new NeumorphicButton();
            cancelButton = new NeumorphicButton();
            ((ISupportInitialize)limitControl).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.Location = new Point(24, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(305, 41);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Add a team member";
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(12, 76);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(100, 27);
            idTextBox.TabIndex = 1;
            // 
            // fullNameTextBox
            // 
            fullNameTextBox.Location = new Point(12, 76);
            fullNameTextBox.Name = "fullNameTextBox";
            fullNameTextBox.Size = new Size(100, 27);
            fullNameTextBox.TabIndex = 2;
            // 
            // departmentComboBox
            // 
            departmentComboBox.Location = new Point(12, 76);
            departmentComboBox.Name = "departmentComboBox";
            departmentComboBox.Size = new Size(121, 28);
            departmentComboBox.TabIndex = 3;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(12, 76);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(100, 27);
            emailTextBox.TabIndex = 4;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(12, 76);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(100, 27);
            phoneTextBox.TabIndex = 5;
            // 
            // limitControl
            // 
            limitControl.Location = new Point(12, 76);
            limitControl.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            limitControl.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            limitControl.Name = "limitControl";
            limitControl.Size = new Size(120, 27);
            limitControl.TabIndex = 6;
            limitControl.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(255, 255, 255);
            saveButton.DialogResult = DialogResult.OK;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.FromArgb(29, 45, 67);
            saveButton.Location = new Point(280, 360);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 38);
            saveButton.TabIndex = 7;
            saveButton.Text = "Add member";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(255, 255, 255);
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(29, 45, 67);
            cancelButton.Location = new Point(404, 360);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(92, 38);
            cancelButton.TabIndex = 8;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            // 
            // TeamMemberEntryForm
            // 
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 237, 245);
            CancelButton = cancelButton;
            ClientSize = new Size(520, 420);
            Controls.Add(titleLabel);
            Controls.Add(idTextBox);
            Controls.Add(fullNameTextBox);
            Controls.Add(departmentComboBox);
            Controls.Add(emailTextBox);
            Controls.Add(phoneTextBox);
            Controls.Add(limitControl);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            Font = new Font("Segoe UI", 9F);
            Name = "TeamMemberEntryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add technician or builder | CheckFix";
            ((ISupportInitialize)limitControl).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private void AddField(string caption, Control input, int y) { Controls.Add(new Label { Text=caption, AutoSize=true, Location=new Point(24,y) }); input.Location=new Point(184,y-4); input.Size=new Size(312,28); Controls.Add(input); }

        private NeumorphicButton saveButton;
        private NeumorphicButton cancelButton;
    }
}

