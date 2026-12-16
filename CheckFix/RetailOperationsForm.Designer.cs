using System.Drawing;
using System.Windows.Forms;

namespace CheckFix;

partial class RetailOperationsForm
{
    private Panel topPanel = null!;
    private Label brandLabel = null!;
    private Label pageTitle = null!;
    private Label pageDescription = null!;

    private void InitializeComponent()
    {
        topPanel = new Panel(); brandLabel = new Label(); pageTitle = new Label(); pageDescription = new Label(); tabs = new TabControl();
        topPanel.SuspendLayout(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; BackColor = NeumorphicTheme.Canvas; ClientSize = new Size(1280, 820); MinimumSize = new Size(1000, 680);
        Font = new Font("Segoe UI", 9F); StartPosition = FormStartPosition.CenterScreen; Text = "Retail and repair operations | CheckFix";
        topPanel.BackColor = NeumorphicTheme.Canvas; topPanel.Dock = DockStyle.Top; topPanel.Height = 112; topPanel.Padding = new Padding(26, 14, 26, 8);
        brandLabel.AutoSize = true; brandLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); brandLabel.ForeColor = Color.FromArgb(64, 112, 167); brandLabel.Location = new Point(29, 12); brandLabel.Text = "CHECKFIX  /  WORKSPACE";
        pageTitle.AutoSize = true; pageTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold); pageTitle.ForeColor = NeumorphicTheme.Ink; pageTitle.Location = new Point(27, 32); pageTitle.Text = "Retail and repair operations";
        pageDescription.AutoSize = true; pageDescription.Font = new Font("Segoe UI", 9F); pageDescription.ForeColor = NeumorphicTheme.Muted; pageDescription.Location = new Point(30, 75); pageDescription.Text = "Sales, trade-ins, customer devices, repair tickets, inventory and reporting.";
        topPanel.Controls.AddRange(new Control[] { brandLabel, pageTitle, pageDescription });
        tabs.Dock = DockStyle.Fill; tabs.Padding = new Point(14, 6); tabs.Name = "operationsTabs";
<<<<<<< HEAD
        string[][] previews =
        {
            new[] { "POS sales", "Sale history", "Buybacks", "Repair tickets", "Customers and devices", "Suppliers and stock", "Dashboard and reports" },
            new[] { "SALE", "CUSTOMER", "CASHIER", "PAYMENT", "SUBTOTAL", "DISCOUNT", "TAX", "TOTAL", "DATE" },
            new[] { "SALE ID", "SOLD AT", "CUSTOMER", "SKU", "PRODUCT", "QTY", "SERIAL NUMBER", "UNIT PRICE", "LINE TOTAL", "SUBTOTAL", "DISCOUNT", "TAX", "SALE TOTAL", "PAYMENT", "CASHIER", "WARRANTY" },
            new[] { "BUYBACK", "CUSTOMER", "PART", "SERIAL", "CONDITION", "VALUE", "PAYOUT", "TESTED", "DATE" },
            new[] { "TICKET", "CUSTOMER", "DEVICE", "SYMPTOMS", "TECHNICIAN", "STATUS", "APPROVAL", "ESTIMATE", "TOTAL", "OPENED", "DUE" },
            new[] { "CUSTOMER ID", "NAME", "EMAIL", "PHONE", "STORE CREDIT", "DEVICES", "PURCHASES", "REPAIRS" },
            new[] { "SKU", "PART", "CONDITION", "COST", "RETAIL", "QTY", "REORDER AT", "LOCATION", "SUPPLIER" },
            new[] { "METRIC", "VALUE", "DETAIL" }
        };
        string[] descriptions =
        {
            "Build a multi-item cart, capture serial numbers, apply the automatic discount, and take payment.",
            "Review the latest itemized POS sales with serial, discount, tax, payment, cashier, and warranty details.",
            "Record customer trade-ins, condition, test results, payout, and stock intake.",
            "Track intake, diagnostics, quote approval, assigned technician, parts, payment, and job status.",
            "Manage customer contact details, store credit, registered devices, and service history.",
            "Review stock and reorder points, receive supplier restocks, and edit shop pricing policies.",
            "Review sales, buybacks, inventory, low-stock warnings, and repair metrics by date range."
        };
        string[] actions = { "New POS sale", "Reprint selected receipt", "Evaluate trade-in / buyback", "Create repair intake ticket", "Register customer", "Receive supplier restock", "Export report CSV" };
        for (int index = 0; index < previews[0].Length; index++)
        {
            string name = previews[0][index];
            TabPage page = new(name) { BackColor = NeumorphicTheme.Canvas, Padding = new Padding(14) };
            Label heading = new() { Text = name, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = NeumorphicTheme.Ink, Location = new Point(18, 14), AutoSize = true };
            Label hint = new() { Text = descriptions[index], ForeColor = NeumorphicTheme.Muted, Location = new Point(20, 51), Size = new Size(1140, 32), AutoSize = false };
            NeumorphicButton action = new() { Text = actions[index], Location = new Point(18, 92), Size = new Size(220, 40) };
            DataGridView grid = new() { Location = new Point(18, 150), Size = new Size(1190, 560), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = index == 2 ? DataGridViewAutoSizeColumnsMode.None : DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, ColumnHeadersHeight = 36, EnableHeadersVisualStyles = false };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 246);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(44, 61, 82);
            foreach (string column in previews[index + 1]) grid.Columns.Add(column.Replace(" ", ""), column);
            grid.Rows.Add(previews[index + 1].Select(column => column).ToArray());
            page.Controls.AddRange(new Control[] { heading, hint, action, grid });
            tabs.TabPages.Add(page);
=======
        // Preview tabs and cards are designer-visible. Runtime replaces these preview pages with role-specific live modules.
        foreach (string name in new[] { "POS sales", "Buybacks", "Repair tickets", "Customers and devices", "Suppliers and stock", "Dashboard and reports" })
        {
            TabPage page = new(name) { BackColor = NeumorphicTheme.Canvas, Padding = new Padding(14) };
            NeumorphicPanel card = new() { Location = new Point(18, 18), Size = new Size(720, 150), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Label heading = new() { Text = name, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = NeumorphicTheme.Ink, Location = new Point(20, 18), AutoSize = true };
            Label hint = new() { Text = "Role-based CheckFix workspace", ForeColor = NeumorphicTheme.Muted, Location = new Point(22, 52), AutoSize = true };
            NeumorphicButton sample = new() { Text = "Create / process record", Location = new Point(22, 88), Size = new Size(200, 38) };
            card.Controls.AddRange(new Control[] { heading, hint, sample }); page.Controls.Add(card); tabs.TabPages.Add(page);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        }
        Controls.Add(tabs); Controls.Add(topPanel); topPanel.ResumeLayout(false); topPanel.PerformLayout(); ResumeLayout(false);
    }
}
