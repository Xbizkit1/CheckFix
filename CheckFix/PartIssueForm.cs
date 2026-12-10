#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class PartIssueForm : Form
    {
        public string BorrowerId => (borrowerComboBox.SelectedItem as Borrower)?.BorrowerId ?? "";
        public string BorrowerName => (borrowerComboBox.SelectedItem as Borrower)?.FullName ?? "";
        public System.DateTime DueDate => dueDatePicker.Value.Date;
        public string CheckoutCondition => conditionComboBox.Text;

        public PartIssueForm() : this("", null) { }
        public PartIssueForm(string borrowerId, DateTime? dueDate = null)
        {
            InitializeComponent(); NeumorphicTheme.Apply(this);
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            borrowerComboBox.DataSource = CheckFixStore.Borrowers.Where(b => b.CanBorrow).ToList();
            borrowerComboBox.DisplayMember = nameof(Borrower.FullName); borrowerComboBox.ValueMember = nameof(Borrower.BorrowerId);
            if (!string.IsNullOrWhiteSpace(borrowerId))
            {
                int index = CheckFixStore.Borrowers.Where(b => b.CanBorrow).ToList().FindIndex(b => b.BorrowerId == borrowerId);
                if (index >= 0 && index < borrowerComboBox.Items.Count) borrowerComboBox.SelectedIndex = index;
                borrowerComboBox.Enabled = false;
            }
            dueDatePicker.MinDate = DateTime.Today;
            dueDatePicker.MaxDate = DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays);
            dueDatePicker.Value = dueDate.HasValue ? dueDate.Value.Date : DateTime.Today.AddDays(Math.Min(7, CheckFixStore.MaximumCheckoutDays));
            if (dueDatePicker.Value < dueDatePicker.MinDate) dueDatePicker.Value = dueDatePicker.MinDate;
            if (dueDatePicker.Value > dueDatePicker.MaxDate) dueDatePicker.Value = dueDatePicker.MaxDate;
        }
        private void saveButton_Click(object sender, System.EventArgs e)
        {
            Borrower borrower = CheckFixStore.FindBorrower(BorrowerId);
            if (borrower == null || !borrower.CanBorrow)
            {
                MessageBox.Show(this, "Select an eligible borrower.", "Borrower not eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None; return;
            }
            DialogResult = DialogResult.OK; Close();
        }
    }
}

