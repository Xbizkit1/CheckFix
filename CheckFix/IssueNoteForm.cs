#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class IssueNoteForm : Form
    {
        public string Note { get { return noteTextBox.Text.Trim(); } }
        public IssueNoteForm() : this("Enter a note.", "Add note | CheckFix") { }
        public IssueNoteForm(string prompt, string title) { InitializeComponent(); Text = title; promptLabel.Text = prompt; NeumorphicTheme.Apply(this); }
    }
}
