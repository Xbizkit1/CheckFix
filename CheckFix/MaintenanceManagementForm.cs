#nullable disable
using System.Globalization;
using System.Windows.Forms;
using CheckFix.Services;
namespace CheckFix
{
    public partial class MaintenanceManagementForm : FeatureFormBase
    {
        public MaintenanceManagementForm() : this("") { }
        public MaintenanceManagementForm(string workOrderId)
        {
            InitializeComponent();
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            ConfigureFeature("PC component repair and maintenance", "Shared service history, availability holds, technician assignment, dates, costs, and work performed.", "Report maintenance", "Start work", "Complete work");
            AddTextColumns("Work order", "Part SKU", "PC component", "Issue", "Technician / vendor", "Reported", "Scheduled", "Completed", "Status", "Cost", "Work performed");
            PrimaryButton.Click += ReportMaintenance; SecondaryButton.Click += async (s,e) => await UpdateStatusAsync("In Progress"); TertiaryButton.Click += CompleteWork;
            ContextMenuStrip menu = new ContextMenuStrip(); menu.Items.Add("Schedule selected work order", null, async (s,e) => await UpdateStatusAsync("Scheduled")); menu.Items.Add("Cancel selected work order", null, CancelWork); RecordsGrid.ContextMenuStrip = menu;
            RefreshRows();
            if (!string.IsNullOrWhiteSpace(workOrderId))
            {
                int index = CheckFixStore.WorkOrders.ToList().FindIndex(w => w.WorkOrderId == workOrderId);
                if (index >= 0 && index < RecordsGrid.Rows.Count) { RecordsGrid.CurrentCell = RecordsGrid.Rows[index].Cells[0]; RecordsGrid.Rows[index].Selected = true; }
            }
        }

        private void RefreshRows()
        {
            RecordsGrid.Rows.Clear();
            foreach (WorkOrder work in CheckFixStore.WorkOrders)
                AddRecord(work.WorkOrderId, work.AssetTag, work.Equipment, work.Issue, work.AssignedTo, work.ReportedOn.ToShortDateString(),
                    work.ScheduledDate?.ToShortDateString() ?? "", work.CompletedDate?.ToShortDateString() ?? "", work.Status,
                    work.Cost.ToString("C2"), work.WorkPerformed);
        }

        private async void ReportMaintenance(object sender, System.EventArgs e)
        {
            string sku = Prompt("Enter the part SKU to report:", "Part SKU").Trim();
            EquipmentItem part = CheckFixStore.FindPart(sku);
            if (part == null) { MessageBox.Show(this, "Choose a PC part SKU from the inventory.", "Part not found", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (part.Status is "Checked Out" or "Retired" or "Lost" or "Under Maintenance") { MessageBox.Show(this, "Return the part first. It may not already be retired, lost, or under an active repair.", "Part unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string issue = Prompt("Describe the fault or inspection requested:", "Reported issue"); if (string.IsNullOrWhiteSpace(issue)) return;
            string technician = Prompt("Enter assigned technician or vendor:", "Assignment"); if (string.IsNullOrWhiteSpace(technician)) technician = "Unassigned";
            string id = CheckFixStore.NextId("M-", CheckFixStore.WorkOrders.Select(w => w.WorkOrderId));
            CheckFixStore.WorkOrders.Add(new WorkOrder(id, part.AssetTag, issue.Trim(), technician.Trim(), "Reported"));
            part.Status = "Under Maintenance"; part.Condition = "Needs Inspection";
            RefreshRows(); SetNotice("Work order created and the shared inventory record is held Under Maintenance.");
            await SaveMaintenanceChangesAsync();
        }

        private async Task UpdateStatusAsync(string status)
        {
            WorkOrder work = SelectedWork(); if (work == null) return;
            if (work.Status is "Completed" or "Cancelled") { MessageBox.Show(this, "A closed work order cannot be reopened.", "Work order closed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (status == "Scheduled")
            {
                string scheduled = Prompt("Enter scheduled date (yyyy-MM-dd):", "Schedule maintenance");
                if (!DateTime.TryParseExact(scheduled.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                { MessageBox.Show(this, "Enter the date in yyyy-MM-dd format.", "Invalid schedule date", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                work.ScheduledDate = date.Date;
            }
            if (status == "In Progress" && work.ScheduledDate == null) work.ScheduledDate = DateTime.Today;
            work.Status = status; RefreshRows(); SetNotice("Work order moved to " + status + ".");
            await SaveMaintenanceChangesAsync();
        }

        private async void CompleteWork(object sender, System.EventArgs e)
        {
            WorkOrder work = SelectedWork(); if (work == null || work.Status is "Completed" or "Cancelled") return;
            string details = Prompt("Enter work performed and cost separated by | (example: Replaced fan | 25.00):", "Repair completion");
            if (string.IsNullOrWhiteSpace(details)) return;
            string[] values = details.Split('|', 2);
            if (values.Length != 2 || string.IsNullOrWhiteSpace(values[0]) || !decimal.TryParse(values[1].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost) || cost < 0)
            { MessageBox.Show(this, "Enter work performed and a non-negative cost separated by |.", "Invalid completion details", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            work.WorkPerformed = values[0].Trim(); work.Cost = cost; work.CompletedDate = DateTime.Today; work.Status = "Completed";
            EquipmentItem part = CheckFixStore.FindPart(work.AssetTag);
            if (part != null && part.Status == "Under Maintenance") { part.Status = "Available"; part.Condition = "Good"; }
            foreach (LoanRecord loan in CheckFixStore.Checkouts.Where(c => c.AssetTag == work.AssetTag && c.Status == "Under Maintenance"))
            {
                loan.Status = "Returned";
                if (string.IsNullOrWhiteSpace(loan.IssueResolution)) loan.IssueResolution = "Resolved by " + work.WorkOrderId + ": " + work.WorkPerformed;
                Borrower borrower = CheckFixStore.FindBorrower(loan.BorrowerId);
                if (borrower != null) CheckFixStore.RefreshBorrowerStanding(borrower);
            }
            RefreshRows(); SetNotice("Completed work, cost, date, and service history saved; part is available again.");
            await SaveMaintenanceChangesAsync();
        }

        private async void CancelWork(object sender, System.EventArgs e)
        {
            WorkOrder work = SelectedWork(); if (work == null) return;
            if (work.Status == "Completed") { MessageBox.Show(this, "Completed work orders are retained as service history.", "Already completed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(this, "Cancel this work order?", "Cancel work order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            work.Status = "Cancelled";
            EquipmentItem part = CheckFixStore.FindPart(work.AssetTag);
            if (part != null && part.Status == "Under Maintenance") { part.Status = "Available"; part.Condition = "Needs Inspection"; }
            RefreshRows(); SetNotice("Work order cancelled and retained in service history.");
            await SaveMaintenanceChangesAsync();
        }

        private async Task SaveMaintenanceChangesAsync()
        {
            try { await CheckFixManager.SaveCurrentIfPersistentAsync(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The maintenance change is visible in this window but could not be saved to MySQL.\n\n" + ex.Message,
                    "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private WorkOrder SelectedWork()
        {
            DataGridViewRow row = SelectedRecord();
            return row == null ? null : CheckFixStore.WorkOrders.FirstOrDefault(w => w.WorkOrderId == Convert.ToString(row.Cells[0].Value));
        }
        private string Prompt(string text, string title) { using IssueNoteForm dialog = new IssueNoteForm(text, title); return dialog.ShowDialog(this) == DialogResult.OK ? dialog.Note : string.Empty; }
    }
}

