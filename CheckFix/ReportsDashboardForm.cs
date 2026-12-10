#nullable disable
using System.IO;
using System.Text;
using System.Windows.Forms;
namespace CheckFix
{
    public partial class ReportsDashboardForm : FeatureFormBase
    {
        private readonly DateTimePicker fromDate = new() { Format = DateTimePickerFormat.Short, Location = new System.Drawing.Point(380, 126), Width = 125, Value = DateTime.Today.AddYears(-1) };
        private readonly DateTimePicker throughDate = new() { Format = DateTimePickerFormat.Short, Location = new System.Drawing.Point(545, 126), Width = 125, Value = DateTime.Today };
        public ReportsDashboardForm()
        {
            InitializeComponent();
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded();
            ConfigureFeature("PC parts reports and dashboard", "Live inventory, reservations, active and overdue issues, utilization, and repair history.", "Refresh summaries", "Export CSV", "Report guide");
            AddTextColumns("Report", "Period", "Count / value", "Summary");
            Controls.Add(new Label { Text = "From", AutoSize = true, Location = new System.Drawing.Point(340, 131) });
            Controls.Add(fromDate);
            Controls.Add(new Label { Text = "Through", AutoSize = true, Location = new System.Drawing.Point(500, 131) });
            Controls.Add(throughDate);
            fromDate.ValueChanged += (s,e) => RefreshSummaries();
            throughDate.ValueChanged += (s,e) => RefreshSummaries();
            PrimaryButton.Click += (s,e) => RefreshSummaries(); SecondaryButton.Click += (s,e) => ExportCsv();
            TertiaryButton.Click += (s,e) => MessageBox.Show(this, "Set the From and Through dates for activity reports, then use Filter records to search the rows. Inventory summaries show current counts. Scheduled maintenance, repair history, overdue reminders, checkouts, reservations, and payments use the selected dates.", "Report guide", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshSummaries();
        }

        private void RefreshSummaries()
        {
            if (fromDate.Value.Date > throughDate.Value.Date)
            {
                SetNotice("The start date must be on or before the end date.");
                return;
            }
            DateTime start = fromDate.Value.Date, end = throughDate.Value.Date;
            bool InRange(DateTime date) => date.Date >= start && date.Date <= end;
            string period = start.ToShortDateString() + " to " + end.ToShortDateString();
            RecordsGrid.Rows.Clear();
            foreach (var group in CheckFixStore.Parts.GroupBy(p => p.Status).OrderBy(g => g.Key))
                AddRecord("Inventory by status", "Current", group.Count() + " part records", group.Key + ": " + string.Join(", ", group.Select(p => p.AssetTag)));
            foreach (var group in CheckFixStore.Parts.GroupBy(p => p.Category).OrderBy(g => g.Key))
                AddRecord("Inventory by category", "Current", group.Sum(p => p.Quantity) + " units", group.Key);
            foreach (var group in CheckFixStore.Parts.GroupBy(p => p.Location).OrderBy(g => g.Key))
                AddRecord("Inventory by location", "Current", group.Sum(p => p.Quantity) + " units", group.Key);
            List<LoanRecord> inPeriodCheckouts = CheckFixStore.Checkouts.Where(c => InRange(c.CheckoutDate)).ToList();
            List<LoanRecord> active = inPeriodCheckouts.Where(c => c.Status == "Checked Out").ToList();
            List<LoanRecord> overdue = active.Where(c => c.DueDate.Date < DateTime.Today).ToList();
            AddRecord("Active checkouts", period, active.Count.ToString(), string.Join(", ", active.Select(c => c.Equipment + " — " + c.Borrower)));
            AddRecord("Overdue checkouts", period, overdue.Count.ToString(), string.Join(", ", overdue.Select(c => c.Equipment + " — " + c.OverdueDays + " days late")));
            List<PaymentRecord> periodPayments = CheckFixStore.Payments.Where(payment => InRange(payment.PaymentDate)).ToList();
            decimal paymentsReceived = periodPayments.Sum(payment => payment.Amount);
            decimal lateFeesOutstanding = CheckFixStore.Checkouts.Sum(loan => loan.OutstandingPenalty);
            AddRecord("Late fee payments", period, paymentsReceived.ToString("C2"), periodPayments.Count + " payment records");
            AddRecord("Outstanding late fees", "Current", lateFeesOutstanding.ToString("C2"), "Calculated penalties less recorded payments");
            List<ReservationRecord> upcoming = CheckFixStore.Reservations.Where(r => (r.Status == "Requested" || r.Status == "Approved") && r.PickupDate >= DateTime.Today && InRange(r.PickupDate)).ToList();
            AddRecord("Upcoming reservations", period, upcoming.Count.ToString(), string.Join(", ", upcoming.Select(r => r.PartName + " — " + r.PickupDate.ToShortDateString())));
            AddRecord("Utilization", "Current", CheckFixStore.Parts.Count == 0 ? "0%" : (100m * active.Count / CheckFixStore.Parts.Count).ToString("0.0") + "%", "Active issues divided by catalog records");
            List<WorkOrder> scheduled = CheckFixStore.WorkOrders.Where(w => w.ScheduledDate.HasValue && InRange(w.ScheduledDate.Value) && (w.Status is "Reported" or "Scheduled" or "In Progress")).OrderBy(w => w.ScheduledDate).ToList();
            AddRecord("Maintenance schedule", period, scheduled.Count.ToString(), string.Join(", ", scheduled.Select(w => w.ScheduledDate?.ToShortDateString() + " — " + w.AssetTag + " — " + w.Status)));
            List<WorkOrder> periodWork = CheckFixStore.WorkOrders.Where(w => InRange(w.ReportedOn)).OrderByDescending(w => w.ReportedOn).ToList();
            AddRecord("Maintenance costs", period, periodWork.Sum(w => w.Cost).ToString("C2"), periodWork.Count + " reported work orders");
            foreach (var work in periodWork)
                AddRecord("Repair history", work.Status, work.Cost.ToString("C2"), work.WorkOrderId + " — " + work.AssetTag + " — " + work.Issue + " — " + work.AssignedTo);
            List<ReminderRecord> reminders = CheckFixStore.Reminders.Where(r => InRange(r.RecordedAt)).ToList();
            AddRecord("Overdue reminders", period, reminders.Count.ToString(), string.Join(", ", reminders.Select(r => r.CheckoutId + " — " + r.Method + " — " + r.RecordedBy)));
            var mostUsed = inPeriodCheckouts.GroupBy(c => c.AssetTag).OrderByDescending(g => g.Sum(c => c.Quantity)).FirstOrDefault();
            AddRecord("Most issued component", period, mostUsed?.Sum(c => c.Quantity).ToString() ?? "0", mostUsed == null ? "No checkout history" : CheckFixStore.FindPart(mostUsed.Key)?.Name ?? mostUsed.Key);
            SetNotice("Report rows refreshed for " + period + ". Inventory rows show current counts; activity rows use the selected dates.");
        }

        private void ExportCsv()
        {
            using SaveFileDialog dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = "checkfix-parts-report.csv" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            StringBuilder csv = new StringBuilder(); csv.AppendLine("Report,Period,Count or value,Summary");
            foreach (DataGridViewRow row in RecordsGrid.Rows)
            {
                if (!row.Visible || row.IsNewRow) continue;
                string[] cells = row.Cells.Cast<DataGridViewCell>().Select(c => "\"" + Convert.ToString(c.Value).Replace("\"", "\"\"") + "\"").ToArray();
                csv.AppendLine(String.Join(",", cells));
            }
            File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8); SetNotice("Filtered report rows exported to CSV.");
        }
    }
}

