#nullable disable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CheckFix.Services;

namespace CheckFix
{
    public partial class FeatureFormBase : Form
    {
        private IContainer components = null;
        protected Label TitleLabel = null;
        protected Label DescriptionLabel = null;
        protected Label NoticeLabel = null;
        protected TextBox FilterTextBox = null;
        protected DataGridView RecordsGrid = null;
        protected Button PrimaryButton = null;
        protected Button SecondaryButton = null;
        protected Button TertiaryButton = null;
        protected Button CloseButton = null;

        public FeatureFormBase()
        {
            InitializeComponent();
            NeumorphicTheme.Apply(this);
        }

        private void ApplyDerivedFormPreview()
        {
            switch (GetType().Name)
            {
                case "EquipmentInventoryForm":
                    ConfigureFeaturePreview("PC parts catalog and inventory", "Manage components, locations, condition, photos, and stock history.", "Add PC part", "Retire selected", "Adjust stock / write-off", "SKU", "PC part", "Category", "Stock", "Location", "Condition", "Status");
                    break;
                case "MaintenanceManagementForm":
                    ConfigureFeaturePreview("PC component repair and maintenance", "Track service history, availability holds, technicians, costs, and work performed.", "Report maintenance", "Start work", "Complete work", "Work order", "Asset SKU", "PC part", "Issue", "Assigned to", "Reported", "Scheduled", "Status", "Cost");
                    break;
                case "PaymentManagementForm":
<<<<<<< HEAD
                    ConfigureFeaturePreview("Payments and receipts", "Review customer payments and print retail or repair receipts.", "Record payment", "Print payment receipt", "Print purchase receipt", "Payment ID", "Sale or invoice", "Customer", "Date", "Amount", "Method", "Received by");
                    break;
                case "ReportsDashboardForm":
                    ConfigureFeaturePreview("PC parts reports and dashboard", "Review sales, buybacks, inventory, low stock, repair workload, turnaround, and service revenue by date.", "Refresh summaries", "Export CSV", "Report guide", "Report", "Period", "Count / value", "Summary");
                    break;
                case "ReservationCheckoutForm":
                    ConfigureFeaturePreview("Reservation records", "Legacy lending records are retained only for existing database compatibility.", "View requests", "Review status", "Close", "Request", "Part SKU", "Status", "Pickup", "Return", "Quantity");
                    break;
                case "ReturnConditionForm":
                    ConfigureFeaturePreview("Legacy return records", "Historical lending records are retained for compatibility; current customer returns are handled through POS and repair workflows.", "View history", "Review condition", "Close", "Record", "Asset SKU", "Condition", "Status", "Notes");
                    break;
                case "UserManagementForm":
                    ConfigureFeaturePreview("Staff account management", "Create and manage staff access for the retail and repair shop.", "Create staff account", "Activate / suspend", "Staff roles", "User ID", "Username", "Name", "Role", "Department", "Status");
=======
                    ConfigureFeaturePreview("Payments and receipts", "Review late-fee balances and print checkout or payment receipts.", "Record late fee payment", "Print payment receipt", "Print checkout slip", "Payment ID", "Receipt", "Checkout", "Customer", "PC part", "Date", "Amount", "Method", "Received by");
                    break;
                case "ReportsDashboardForm":
                    ConfigureFeaturePreview("PC parts reports and dashboard", "Inventory, reservations, active issues, overdue items, payments, and repair history.", "Refresh summaries", "Export CSV", "Report guide", "Report", "Period", "Count / value", "Summary");
                    break;
                case "ReservationCheckoutForm":
                    ConfigureFeaturePreview("Part reservations and issues", "Review availability, customer eligibility, date conflicts, issue details, and receipts.", "Create request", "Approve / decline", "Check out / cancel", "Request", "Part SKU", "PC part", "Customer", "Pickup", "Return", "Status", "Issued", "Due");
                    break;
                case "ReturnConditionForm":
                    ConfigureFeaturePreview("PC part returns and condition assessment", "Record return condition, accessories, late fees, and issue resolutions.", "Return in good condition", "Return with damage", "Review / resolve issue", "Checkout", "Asset SKU", "PC part", "Customer", "Due", "Checkout condition", "Return condition", "Status", "Late fee");
                    break;
                case "UserManagementForm":
                    ConfigureFeaturePreview("User and borrower setup", "Manage staff access and register customer profiles.", "Create user account", "Activate / suspend", "Edit policies", "User ID", "Username", "Name", "Role", "Department", "Status");
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
                    break;
            }
        }

        protected void ConfigureFeature(string title, string description, string primary, string secondary, string tertiary)
        {
            Text = title + " | CheckFix";
            TitleLabel.Text = title;
            DescriptionLabel.Text = description;
            PrimaryButton.Text = primary;
            SecondaryButton.Text = secondary;
            TertiaryButton.Text = tertiary;
        }

        protected void ConfigureFeaturePreview(string title, string description, string primary, string secondary, string tertiary, params string[] columns)
        {
            ConfigureFeature(title, description, primary, secondary, tertiary);
            RecordsGrid.Columns.Clear();
            foreach (string column in columns)
                RecordsGrid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = column.Replace(" ", ""),
                    HeaderText = column.ToUpperInvariant(),
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            NoticeLabel.Text = "Designer preview · live records load when the application opens.";
        }

        protected void SetNotice(string message) { NoticeLabel.Text = message; }

        protected override async void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            try { await CheckFixManager.SaveCurrentIfPersistentAsync(); }
            catch (Exception ex) { MessageBox.Show("Changes could not be saved to MySQL.\n\n" + ex.Message, "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        protected void AddTextColumns(params string[] names)
        {
            RecordsGrid.Columns.Clear();
            foreach (string name in names)
                RecordsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = name.Replace(" ", ""), HeaderText = name.ToUpperInvariant(), SortMode = DataGridViewColumnSortMode.Automatic });
        }

        protected int AddRecord(params string[] values) { return RecordsGrid.Rows.Add(values); }

        protected DataGridViewRow SelectedRecord()
        {
            if (RecordsGrid.CurrentRow == null || RecordsGrid.CurrentRow.IsNewRow)
            {
                MessageBox.Show(this, "Select a record first.", "Select a record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return RecordsGrid.CurrentRow;
        }

        private void FilterTextBox_TextChanged(object sender, System.EventArgs e)
        {
            string query = FilterTextBox.Text.Trim();
            foreach (DataGridViewRow row in RecordsGrid.Rows)
                row.Visible = query.Length == 0 || row.Cells.Cast<DataGridViewCell>().Any(cell => Convert.ToString(cell.Value).IndexOf(query, System.StringComparison.OrdinalIgnoreCase) >= 0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }
}


