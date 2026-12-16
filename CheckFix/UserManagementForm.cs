#nullable disable
<<<<<<< HEAD
=======
using System.Drawing;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
using System.Windows.Forms;
namespace CheckFix
{
    public partial class UserManagementForm : FeatureFormBase
    {
<<<<<<< HEAD
=======
        private readonly Button registerBorrowerButton = new NeumorphicButton();

>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        public UserManagementForm() : this(null) { }

        public UserManagementForm(UserAccount user)
        {
            bool isManager = user == null || user.Role == "Admin / Shop Manager";
            InitializeComponent();
            CheckFixStore.EnsureSeeded();
<<<<<<< HEAD
            ConfigureFeature("Staff account management",
                "Managers create and manage staff access for the retail and repair shop.",
                "Create staff account", "Activate / suspend", "Staff roles");
=======
            ConfigureFeature(isManager ? "User and borrower setup" : "Borrower registration",
                isManager ? "Managers control staff access, shop policies, and customer registration." : "Register customer profiles for point-of-sale and repair intake.",
                isManager ? "Create user account" : "Register borrower", "Activate / suspend", "Edit policies");
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            AddTextColumns("User ID", "Username", "Name", "Role", "Department", "Status");
            if (isManager)
            {
                RefreshAccounts();
                PrimaryButton.Click += CreateAccount;
                SecondaryButton.Click += ToggleAccount;
<<<<<<< HEAD
                TertiaryButton.Visible = false;
            }
            else
            {
                PrimaryButton.Visible = false;
=======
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
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
                SecondaryButton.Visible = false;
                TertiaryButton.Visible = false;
                FilterTextBox.Visible = false;
                RecordsGrid.Visible = false;
<<<<<<< HEAD
                SetNotice("Customer profiles are managed from the Customers and devices workspace.");
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
<<<<<<< HEAD
            UserAccount account = UserAccount.Create(CheckFixStore.NextId("U-", CheckFixStore.Users.Select(u => u.UserId)), username.Trim(), password, display.Trim(), role, department?.Trim() ?? "");
            CheckFixStore.Users.Add(account);
            RefreshAccounts();
            SetNotice("Account created in the shared CheckFix session. Its access role is detected automatically at sign-in.");
=======
            UserAccount account = new UserAccount(CheckFixStore.NextId("U-", CheckFixStore.Users.Select(u => u.UserId)), username.Trim(), password, display.Trim(), role, department?.Trim() ?? "");
            CheckFixStore.Users.Add(account);
            RefreshAccounts();
            SetNotice("Account created in the shared CheckFix session. It can now sign in using its selected role.");
        }

        private void RegisterBorrower(object sender, EventArgs e)
        {
            if (!EntryDialogForm.TryShow(this, "Register customer profile", out var values,
                new EntryField("id", "Customer ID — Unique profile identifier used to locate this borrower.", "text"), new EntryField("name", "Customer full name — Name used on reservations and checkout receipts.", "text"),
                new EntryField("department", "Department or class — Customer’s school, team, or organizational group.", "choice", CheckFixStore.GetDepartmentOptions().ToArray()),
                new EntryField("email", "Email address — Contact address for notices and account follow-up.", "text"), new EntryField("phone", "Phone number — Contact number including area or country code when needed.", "text"),
                new EntryField("limit", "Maximum active loans — Highest number of checked-out or reserved units allowed by policy.", "number", Minimum: 1, Maximum: 50, Initial: CheckFixStore.DefaultBorrowingLimit.ToString()))) return;
            if (CheckFixStore.Borrowers.Any(b => b.BorrowerId.Equals(values["id"], StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, "That borrower ID is already in use.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                CheckFixStore.Borrowers.Add(new Borrower(values["id"], values["name"], values["department"], values["email"], values["phone"], int.Parse(values["limit"])));
                SetNotice("Borrower profile registered. Borrowers do not sign in; staff process their checkouts.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Check borrower details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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

<<<<<<< HEAD
=======
        private void EditPolicy(object sender, System.EventArgs e)
        {
            if (!EntryDialogForm.TryShow(this, "Checkout and overdue policies", out var values,
                new EntryField("days", "Maximum checkout duration — Longest permitted issue period, in whole calendar days.", "number", Minimum: 1, Maximum: 365, Initial: CheckFixStore.MaximumCheckoutDays.ToString()),
                new EntryField("limit", "Default borrowing limit — Maximum number of items a newly registered borrower may hold.", "number", Minimum: 1, Maximum: 50, Initial: CheckFixStore.DefaultBorrowingLimit.ToString()),
                new EntryField("fee", "Daily overdue fee — Currency amount charged for each overdue day; enter zero to disable fees.", "decimal", Minimum: 0, Maximum: 100000, Initial: CheckFixStore.DailyOverduePenalty.ToString(System.Globalization.CultureInfo.InvariantCulture)))) return;
            int days = int.Parse(values["days"]), limit = int.Parse(values["limit"]); decimal fee = decimal.Parse(values["fee"], System.Globalization.CultureInfo.InvariantCulture);
            CheckFixStore.MaximumCheckoutDays = days;
            CheckFixStore.DefaultBorrowingLimit = limit;
            CheckFixStore.DailyOverduePenalty = fee;
            SetNotice("Policy updated: max checkout " + days + " days; default limit " + limit + "; daily overdue fee " + fee.ToString("C2") + ".");
        }

>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }
}




