#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class TeamMemberEntryForm : Form
    {
        public string BorrowerId => idTextBox.Text.Trim();
        public string FullName => fullNameTextBox.Text.Trim();
        public string Department => departmentComboBox.Text.Trim();
        public string Email => emailTextBox.Text.Trim();
        public string Phone => phoneTextBox.Text.Trim();
        public int Limit => Decimal.ToInt32(limitControl.Value);
        public TeamMemberEntryForm()
        {
            InitializeComponent(); NeumorphicTheme.Apply(this);
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            limitControl.Value = Math.Clamp(CheckFixStore.DefaultBorrowingLimit, (int)limitControl.Minimum, (int)limitControl.Maximum);
        }
        public TeamMemberEntryForm(Borrower borrower) : this()
        {
            Text = "Edit team member | CheckFix"; titleLabel.Text = "Edit borrower profile"; saveButton.Text = "Save changes";
            idTextBox.Text = borrower.BorrowerId; idTextBox.ReadOnly = true; fullNameTextBox.Text = borrower.FullName;
            departmentComboBox.Text = borrower.DepartmentOrClass; emailTextBox.Text = borrower.Email; phoneTextBox.Text = borrower.Phone;
            limitControl.Value = Math.Clamp(borrower.BorrowingLimit, (int)limitControl.Minimum, (int)limitControl.Maximum);
        }
        private void saveButton_Click(object sender, System.EventArgs e)
        {
            if (BorrowerId.Length == 0 || FullName.Length == 0 || Department.Length == 0) { MessageBox.Show(this, "Borrower ID, full name, and department are required.", "Missing details", MessageBoxButtons.OK, MessageBoxIcon.Warning); DialogResult = DialogResult.None; return; }
            DialogResult = DialogResult.OK; Close();
        }
    }
}
