#nullable disable
using System.Globalization;
using System.Windows.Forms;
namespace CheckFix
{
    public partial class MaintenanceManagementForm : FeatureFormBase
    {
        public MaintenanceManagementForm() : this("") { }
        public MaintenanceManagementForm(string workOrderId)
        {
            InitializeComponent(); CheckFixStore.EnsureSeeded();
            ConfigureFeature("PC component repair and maintenance", "Shared service history, availability holds, technician assignment, dates, costs, and work performed.", "Report maintenance", "Start work", "Complete work");
            AddTextColumns("Work order", "Part SKU", "PC component", "Issue", "Technician / vendor", "Reported", "Scheduled", "Completed", "Status", "Cost", "Work performed");
            PrimaryButton.Click += ReportMaintenance; SecondaryButton.Click += (s,e) => UpdateStatus("In Progress"); TertiaryButton.Click += CompleteWork;
            ContextMenuStrip menu = new ContextMenuStrip(); menu.Items.Add("Schedule selected work order", null, (s,e) => UpdateStatus("Scheduled")); menu.Items.Add("Cancel selected work order", null, CancelWork); RecordsGrid.ContextMenuStrip = menu;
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

        private void ReportMaintenance(object sender, System.EventArgs e)
        {
            if (!EntryDialogForm.TryShow(this, "Report component maintenance", out var values,
                new EntryField("part", "Affected part — Select the inventory component requiring inspection or repair.", "choice", CheckFixStore.Parts.Select(p => $"{p.AssetTag} — {p.Name}").ToArray()),
                new EntryField("issue", "Reported fault — Describe the symptom or inspection task for the technician.", "multiline"),
                new EntryField("technician", "Assigned technician or vendor — Enter the person or service provider responsible.", "text"))) return;
            string sku = values["part"].Split(' ')[0];
            EquipmentItem part = CheckFixStore.FindPart(sku);
            if (part == null) { MessageBox.Show(this, "Choose a PC part SKU from the inventory.", "Part not found", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (part.Status is "Checked Out" or "Retired" or "Lost" or "Under Maintenance") { MessageBox.Show(this, "Return the part first. It may not already be retired, lost, or under an active repair.", "Part unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string issue = values["issue"], technician = values["technician"];
            if (string.IsNullOrWhiteSpace(issue)) return;
            if (string.IsNullOrWhiteSpace(technician)) technician = "Unassigned";
            string id = CheckFixStore.NextId("M-", CheckFixStore.WorkOrders.Select(w => w.WorkOrderId));
            CheckFixStore.WorkOrders.Add(new WorkOrder(id, part.AssetTag, issue.Trim(), technician.Trim(), "Reported"));
            part.Status = "Under Maintenance"; part.Condition = "Needs Inspection";
            RefreshRows(); SetNotice("Work order created and the shared inventory record is held Under Maintenance.");
        }

        private void UpdateStatus(string status)
        {
            WorkOrder work = SelectedWork(); if (work == null) return;
            if (work.Status is "Completed" or "Cancelled") { MessageBox.Show(this, "A closed work order cannot be reopened.", "Work order closed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (status == "Scheduled")
            {
                if (!EntryDialogForm.TryShow(this, "Schedule maintenance", out var values,
                    new EntryField("date", "Scheduled work date — Date this work order is expected to begin.", "date", Initial: (work.ScheduledDate ?? DateTime.Today).ToString("yyyy-MM-dd")))) return;
                if (!DateTime.TryParseExact(values["date"], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) return;
                work.ScheduledDate = date.Date;
            }
            if (status == "In Progress" && work.ScheduledDate == null) work.ScheduledDate = DateTime.Today;
            work.Status = status; RefreshRows(); SetNotice("Work order moved to " + status + ".");
        }

        private void CompleteWork(object sender, System.EventArgs e)
        {
            WorkOrder work = SelectedWork(); if (work == null || work.Status is "Completed" or "Cancelled") return;
            if (!EntryDialogForm.TryShow(this, "Complete maintenance work", out var values,
                new EntryField("work", "Work performed — Describe the inspection, repair, and parts or labor completed.", "multiline", Initial: work.WorkPerformed),
                new EntryField("cost", "Total service cost — Enter the total non-negative amount charged for this work order.", "decimal", Minimum: 0, Maximum: 100000000, Initial: work.Cost.ToString(CultureInfo.InvariantCulture)))) return;
            if (string.IsNullOrWhiteSpace(values["work"]) || !decimal.TryParse(values["cost"], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost) || cost < 0)
            { MessageBox.Show(this, "Enter the work performed and a non-negative service cost.", "Invalid completion details", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            work.WorkPerformed = values["work"]; work.Cost = cost; work.CompletedDate = DateTime.Today; work.Status = "Completed";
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
        }

        private void CancelWork(object sender, System.EventArgs e)
        {
            WorkOrder work = SelectedWork(); if (work == null) return;
            if (work.Status == "Completed") { MessageBox.Show(this, "Completed work orders are retained as service history.", "Already completed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show(this, "Cancel this work order?", "Cancel work order", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            work.Status = "Cancelled";
            EquipmentItem part = CheckFixStore.FindPart(work.AssetTag);
            if (part != null && part.Status == "Under Maintenance") { part.Status = "Available"; part.Condition = "Needs Inspection"; }
            RefreshRows(); SetNotice("Work order cancelled and retained in service history.");
        }

        private WorkOrder SelectedWork()
        {
            DataGridViewRow row = SelectedRecord();
            return row == null ? null : CheckFixStore.WorkOrders.FirstOrDefault(w => w.WorkOrderId == Convert.ToString(row.Cells[0].Value));
        }
    }
}

