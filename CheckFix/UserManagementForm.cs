#nullable disable
using System.Drawing;
using System.Windows.Forms;
namespace CheckFix
{
    public partial class UserManagementForm : FeatureFormBase
    {
        private readonly Button registerBorrowerButton = new NeumorphicButton();

        public UserManagementForm() : this(null) { }

        public UserManagementForm(UserAccount user)
        {
            bool isManager = user == null || user.Role == "Admin / Equipment Manager";
            InitializeComponent();
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            ConfigureFeature(isManager ? "User and borrower setup" : "Borrower registration",
                isManager ? "Managers manage staff accounts and policies. Register equipment borrowers here as needed." : "Register a borrower profile so staff can process equipment reservations and checkouts.",
                isManager ? "Create user account" : "Register borrower", "Activate / suspend", "Edit policies");
            AddTextColumns("User ID", "Username", "Name", "Role", "Department", "Status");
            if (isManager)
            {
                RefreshAccounts();
                PrimaryButton.Click += CreateAccount;
                SecondaryButton.Click += ToggleAccount;
                TertiaryButton.Click += EditPolicy;
                registerBorrowerButton.Text = "Register borrower";
                registerBorrowerButton.Location = new Point(595, 166);
                registerBorrowerButton.Size = new Size(180, 38);
                registerBorrowerButton.Click += RegisterBorrower;
                Controls.Add(registerBorrowerButton);
                NeumorphicTheme.Apply(registerBorrowerButton);
            }
            else
            {
                PrimaryButton.Click += RegisterBorrower;
                SecondaryButton.Visible = false;
                TertiaryButton.Visible = false;
                FilterTextBox.Visible = false;
                RecordsGrid.Visible = false;
            }
        }

        private void RefreshAccounts()
        {
            RecordsGrid.Rows.Clear();
            foreach (UserAccount user in CheckFixStore.Users)
                AddRecord(user.UserId, user.Username, user.DisplayName, user.Role, user.Department, user.IsActive ? "Active" : "Suspended");
        }

        private void CreateAccount(object sender, System.EventArgs e)
        {
            string username = Prompt("Enter a unique username:", "New account");
            if (string.IsNullOrWhiteSpace(username)) return;
            if (CheckFixStore.Users.Any(u => u.Username.Equals(username.Trim(), System.StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "That username already exists.", "Duplicate username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string display = Prompt("Enter the person's display name:", "New account");
            string password = Prompt("Set a demo password:", "New account password");
            string role = Prompt("Enter role exactly: Admin / Equipment Manager or Staff:", "Account role");
            string department = PromptDepartment();
            if (string.IsNullOrWhiteSpace(display) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(department) ||
                role is not ("Admin / Equipment Manager" or "Staff"))
            {
                MessageBox.Show(this, "Name, password, department, and either Admin / Equipment Manager or Staff are required.", "Account not created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UserAccount account = new UserAccount(CheckFixStore.NextId("U-", CheckFixStore.Users.Select(u => u.UserId)), username.Trim(), password, display.Trim(), role, department?.Trim() ?? "");
            CheckFixStore.Users.Add(account);
            RefreshAccounts();
            SetNotice("Account created in the shared CheckFix session. It can now sign in using its selected role.");
        }

        private void RegisterBorrower(object sender, EventArgs e)
        {
            using TeamMemberEntryForm dialog = new();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (CheckFixStore.Borrowers.Any(b => b.BorrowerId.Equals(dialog.BorrowerId, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "That borrower ID is already in use.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                CheckFixStore.Borrowers.Add(new Borrower(dialog.BorrowerId, dialog.FullName, dialog.Department, dialog.Email, dialog.Phone, dialog.Limit));
                SetNotice("Borrower profile registered. Borrowers do not sign in; staff process their checkouts.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Check borrower details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToggleAccount(object sender, System.EventArgs e)
        {
            DataGridViewRow row = SelectedRecord();
            if (row == null) return;
            UserAccount account = CheckFixStore.Users.FirstOrDefault(u => u.UserId == Convert.ToString(row.Cells[0].Value));
            if (account == null) return;
            if (account.Username.Equals("manager", System.StringComparison.OrdinalIgnoreCase) && account.IsActive)
            {
                MessageBox.Show(this, "The initial manager account cannot be suspended.", "Protected account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            account.IsActive = !account.IsActive;
            RefreshAccounts();
            SetNotice("Account status saved in the shared session. Suspended accounts cannot sign in.");
        }

        private void EditPolicy(object sender, System.EventArgs e)
        {
            string daysText = Prompt("Maximum checkout duration in days (1–365):", "Checkout policy");
            if (!int.TryParse(daysText, out int days) || days < 1 || days > 365) return;
            string limitText = Prompt("Default borrowing limit (1–50):", "Borrowing policy");
            if (!int.TryParse(limitText, out int limit) || limit < 1 || limit > 50) return;
            string feeText = Prompt("Daily overdue fee (currency amount, 0 disables fees):", "Overdue policy");
            if (!decimal.TryParse(feeText, System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out decimal fee) || fee < 0) return;
            CheckFixStore.MaximumCheckoutDays = days;
            CheckFixStore.DefaultBorrowingLimit = limit;
            CheckFixStore.DailyOverduePenalty = fee;
            SetNotice("Policy updated: max checkout " + days + " days; default limit " + limit + "; daily overdue fee " + fee.ToString("C2") + ".");
        }

        private string Prompt(string message, string title)
        {
            using IssueNoteForm dialog = new IssueNoteForm(message, title);
            return dialog.ShowDialog(this) == DialogResult.OK ? dialog.Note : "";
        }

        private string PromptDepartment()
        {
            using DepartmentPickerForm dialog = new();
            return dialog.ShowDialog(this) == DialogResult.OK ? dialog.Department : "";
        }
    }
}




