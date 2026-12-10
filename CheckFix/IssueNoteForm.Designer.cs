#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace CheckFix
{
    partial class IssueNoteForm
    {
        private IContainer components = null;
        private Label promptLabel = null;
        private TextBox noteTextBox = null;
        private Button saveButton = null;
        private Button cancelButton = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new Container(); promptLabel = new Label(); noteTextBox = new TextBox(); saveButton = new NeumorphicButton(); cancelButton = new NeumorphicButton();
            SuspendLayout(); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(232,237,245); ClientSize = new Size(480,210); StartPosition = FormStartPosition.CenterParent; Text = "Add note | CheckFix"; Font = new Font("Segoe UI",9F);
            promptLabel.AutoSize = true; promptLabel.Location = new Point(24,24); promptLabel.Text = "Enter a note:";
            noteTextBox.Location = new Point(26,58); noteTextBox.Size = new Size(428,30);
            saveButton.Location = new Point(258,132); saveButton.Size = new Size(100,38); saveButton.Text = "Save"; saveButton.DialogResult = DialogResult.OK;
            cancelButton.Location = new Point(372,132); cancelButton.Size = new Size(82,38); cancelButton.Text = "Cancel"; cancelButton.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] {promptLabel,noteTextBox,saveButton,cancelButton}); AcceptButton=saveButton; CancelButton=cancelButton; ResumeLayout(false); PerformLayout();
        }
    }
}

