#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class ReturnConditionForm : FeatureFormBase
    {
        private readonly string currentStaff;
        public ReturnConditionForm() : this("") { }
        public ReturnConditionForm(string checkoutId) : this(checkoutId, "Staff") { }
        public ReturnConditionForm(string checkoutId, string staffName)
        {
            currentStaff = string.IsNullOrWhiteSpace(staffName) ? "Staff" : staffName;
            InitializeComponent();
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            ConfigureFeature("PC part returns and condition assessment", "Assess active shared checkouts, record accessories and condition, calculate late days and fees, and resolve reported issues.", "Return in good condition", "Return with damage", "Review / resolve issue");
            AddTextColumns("Checkout", "Asset SKU", "PC part", "Borrower", "Due", "Checkout condition", "Return condition", "Accessories", "Issue notes", "Status", "Actual return", "Overdue days", "Late fee", "Photo", "Resolution");
            RefreshRows();
            if (!string.IsNullOrWhiteSpace(checkoutId))
            {
                int index = CheckFixStore.Checkouts.ToList().FindIndex(c => c.CheckoutId == checkoutId);
                if (index >= 0 && index < RecordsGrid.Rows.Count) { RecordsGrid.CurrentCell = RecordsGrid.Rows[index].Cells[0]; RecordsGrid.Rows[index].Selected = true; }
            }
            PrimaryButton.Click += (s, e) => ReturnPart(false); SecondaryButton.Click += (s, e) => ReturnPart(true); TertiaryButton.Click += (s, e) => ReviewIssue();
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Record overdue reminder", null, RecordReminder);
            menu.Items.Add("View reminder history", null, ViewReminders);
            RecordsGrid.ContextMenuStrip = menu;
        }

        private void RecordReminder(object sender, EventArgs e)
        {
            LoanRecord loan = SelectedLoan();
            if (loan == null || loan.Status != "Checked Out" || loan.DueDate.Date >= DateTime.Today)
            {
                MessageBox.Show(this, "Select an active overdue checkout first.", "Reminder not recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using IssueNoteForm dialog = new IssueNoteForm("Enter the reminder method and summary (for example: Email — due date notice sent):", "Record overdue reminder");
            if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.Note)) return;
            string[] parts = dialog.Note.Split('—', 2);
            string method = parts.Length > 1 ? parts[0].Trim() : "Other";
            string details = parts.Length > 1 ? parts[1].Trim() : parts[0].Trim();
            if (method.Length > 40)
            {
                MessageBox.Show(this, "Keep the reminder method to 40 characters or fewer.", "Reminder not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CheckFixStore.Reminders.Add(new ReminderRecord(CheckFixStore.NextId("REM-", CheckFixStore.Reminders.Select(r => r.ReminderId)), loan.CheckoutId,
                DateTime.Now, currentStaff, method, details));
            SetNotice("Reminder recorded for " + loan.CheckoutId + ". The app logs reminders; it does not send messages automatically.");
        }

        private void ViewReminders(object sender, EventArgs e)
        {
            LoanRecord loan = SelectedLoan(); if (loan == null) return;
            string history = string.Join(Environment.NewLine, CheckFixStore.Reminders.Where(r => r.CheckoutId == loan.CheckoutId).OrderByDescending(r => r.RecordedAt)
                .Select(r => $"{r.RecordedAt:g}  {r.Method}  by {r.RecordedBy}: {r.Details}"));
            MessageBox.Show(this, string.IsNullOrWhiteSpace(history) ? "No reminders have been recorded for this checkout." : history,
                loan.CheckoutId + " reminders", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private LoanRecord SelectedLoan()
        {
            DataGridViewRow row = SelectedRecord();
            return row == null ? null : CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == Convert.ToString(row.Cells[0].Value));
        }

        private void RefreshRows()
        {
            RecordsGrid.Rows.Clear();
            foreach (LoanRecord loan in CheckFixStore.Checkouts)
                AddRecord(loan.CheckoutId, loan.AssetTag, loan.Equipment, loan.Borrower, loan.DueDate.ToShortDateString(), loan.CheckoutCondition,
                    loan.ReturnCondition, loan.Accessories, loan.IssueNotes, loan.Status, loan.ReturnDate?.ToShortDateString() ?? "",
                    loan.OverdueDays.ToString(), loan.Penalty.ToString("C2"), loan.ReturnPhotoPath, loan.IssueResolution);
        }

        private void ReturnPart(bool damaged)
        {
            DataGridViewRow row = SelectedRecord(); if (row == null) return;
            LoanRecord loan = CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == Convert.ToString(row.Cells[0].Value));
            if (loan == null || loan.Status != "Checked Out")
            { MessageBox.Show(this, "Select an active checkout.", "Checkout already closed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using IssueNoteForm dialog = new IssueNoteForm(damaged ? "Describe the fault, damage, or missing accessories:" : "List the accessories or components returned:", damaged ? "Return issue details" : "Return accessories");
            if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.Note)) return;
            loan.ReturnCondition = damaged ? "Damaged / incomplete" : "Good";
            loan.Accessories = dialog.Note.Trim();
            loan.IssueNotes = damaged ? dialog.Note.Trim() : string.Equals(loan.CheckoutCondition, loan.ReturnCondition, StringComparison.OrdinalIgnoreCase) ? "No condition change" : "Return condition differs from checkout condition; review required.";
            loan.ReturnDate = DateTime.Today;
            loan.Status = damaged ? "Under Maintenance" : "Returned";
            int lateDays = loan.OverdueDays;
            loan.Penalty = lateDays * CheckFixStore.DailyOverduePenalty;
            EquipmentItem part = CheckFixStore.FindPart(loan.AssetTag);
            if (part != null) { part.Condition = loan.ReturnCondition; part.Status = damaged ? "Under Maintenance" : "Available"; }
            if (!damaged) CheckFixStore.RecalculatePartStatus(loan.AssetTag);
            CheckFixStore.FindBorrower(loan.BorrowerId)?.RecordReturn(loan.Quantity, lateDays > 0, damaged);
            ReservationRecord reservation = CheckFixStore.Reservations.FirstOrDefault(r => r.RequestId == loan.ReservationId);
            if (reservation != null) reservation.Status = "Returned";
            if (damaged)
            {
                string id = CheckFixStore.NextId("M-", CheckFixStore.WorkOrders.Select(w => w.WorkOrderId));
                CheckFixStore.WorkOrders.Add(new WorkOrder(id, loan.AssetTag, loan.IssueNotes, "Unassigned", "Reported"));
                using OpenFileDialog photo = new OpenFileDialog { Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*", Title = "Optional damage photo" };
                if (photo.ShowDialog(this) == DialogResult.OK) loan.ReturnPhotoPath = photo.FileName;
            }
            RefreshRows(); SetNotice("Return saved to shared checkout history. Overdue days and configured fee: " + lateDays + " days, " + loan.Penalty.ToString("C2") + ".");
        }

        private void ReviewIssue()
        {
            DataGridViewRow row = SelectedRecord(); if (row == null) return;
            LoanRecord loan = CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == Convert.ToString(row.Cells[0].Value));
            if (loan == null) return;
            if (loan.Status is "Under Maintenance" or "Lost")
            {
                using IssueNoteForm dialog = new IssueNoteForm("Record the review, resolution, or charge decision:", "Review return issue");
                if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.Note))
                {
                    loan.IssueResolution = dialog.Note.Trim();
                    Borrower borrower = CheckFixStore.FindBorrower(loan.BorrowerId);
                    if (borrower != null) CheckFixStore.RefreshBorrowerStanding(borrower);
                    SetNotice(loan.Status == "Lost" ? "Lost-item review saved. Use the inventory recovery action if the part was found." : "Issue review saved. The part stays unavailable until its maintenance work order is completed.");
                }
            }
            else MessageBox.Show(this, "Condition: " + loan.ReturnCondition + "\nAccessories: " + loan.Accessories + "\nIssue: " + loan.IssueNotes + "\nResolution: " + loan.IssueResolution + "\nPhoto: " + loan.ReturnPhotoPath + "\nOverdue days: " + loan.OverdueDays + "\nLate fee: " + loan.Penalty.ToString("C2"), "Return details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshRows();
        }

        private void ReturnConditionForm_Load(object sender, EventArgs e)
        {

        }
    }
}

