#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class UserManagementForm : FeatureFormBase
    {
        public UserManagementForm() : this(null) { }

        public UserManagementForm(UserAccount user)
        {
            bool isManager = user == null || user.Role == "Admin / Shop Manager";
            InitializeComponent();
            CheckFixStore.EnsureSeeded();
            ConfigureFeature("Staff account management",
                "Managers create and manage staff access for the retail and repair shop.",
                "Create staff account", "Activate / suspend", "Staff roles");
            AddTextColumns("User ID", "Username", "Name", "Role", "Department", "Status");
            if (isManager)
            {
                RefreshAccounts();
                PrimaryButton.Click += CreateAccount;
                SecondaryButton.Click += ToggleAccount;
                TertiaryButton.Visible = false;
            }
            else
            {
                PrimaryButton.Visible = false;
                SecondaryButton.Visible = false;
                TertiaryButton.Visible = false;
                FilterTextBox.Visible = false;
                RecordsGrid.Visible = false;
                SetNotice("Customer profiles are managed from the Customers and devices workspace.");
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
            if (!EntryDialogForm.TryShow(this, "Create staff account", out var values,
                new EntryField("username", "Login username — Unique name the staff member will enter when signing in.", "text"),
                new EntryField("display", "Staff display name — Full name shown in transaction and activity records.", "text"),
                new EntryField("password", "Initial password — Temporary sign-in password for the new account.", "password"),
                new EntryField("role", "Access role — Select the permissions needed for this staff member’s duties.", "choice", new[] { "Admin / Shop Manager", "Cashier / Sales Staff", "Technician" }),
                new EntryField("department", "Department — Team or work area associated with this account.", "choice", CheckFixStore.GetDepartmentOptions().ToArray()))) return;
            string username = values["username"];
            if (CheckFixStore.Users.Any(u => u.Username.Equals(username.Trim(), System.StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "That username already exists.", "Duplicate username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string display = values["display"], password = values["password"], role = values["role"], department = values["department"];
            if (string.IsNullOrWhiteSpace(display) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(department) ||
                role is not ("Admin / Shop Manager" or "Cashier / Sales Staff" or "Technician"))
            {
                MessageBox.Show(this, "Name, password, department, and a valid shop role are required.", "Account not created", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UserAccount account = UserAccount.Create(CheckFixStore.NextId("U-", CheckFixStore.Users.Select(u => u.UserId)), username.Trim(), password, display.Trim(), role, department?.Trim() ?? "");
            CheckFixStore.Users.Add(account);
            RefreshAccounts();
            SetNotice("Account created in the shared CheckFix session. Its access role is detected automatically at sign-in.");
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

    }
}




