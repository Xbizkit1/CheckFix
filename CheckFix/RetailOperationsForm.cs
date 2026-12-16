using System.Drawing;

namespace CheckFix;

/// <summary>Retail point-of-sale, trade-in and customer repair workflows.</summary>
public sealed partial class RetailOperationsForm : Form
{
    private UserAccount user = null!;
    private TabControl tabs = null!;
    private readonly Dictionary<string, DataGridView> grids = new();
    private Dictionary<string, string> entryValues = new(StringComparer.OrdinalIgnoreCase);
    private DateTimePicker reportFrom = null!;
    private DateTimePicker reportTo = null!;
<<<<<<< HEAD
    private TextBox stockSearch = null!;
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721

    public RetailOperationsForm()
    {
        InitializeComponent();
        NeumorphicTheme.Apply(this);
<<<<<<< HEAD
=======
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        user = new UserAccount("DESIGN", "design", "", "Designer Preview", "Admin / Shop Manager", "Design");
        ShopStore.EnsureSeeded();
        BuildWorkspace(0);
    }

    public RetailOperationsForm(UserAccount account, int initialTab = 0)
    {
        InitializeComponent();
        user = account;
        ShopStore.EnsureSeeded();
        BuildWorkspace(initialTab);
    }

    private void BuildWorkspace(int initialTab)
    {
        tabs.TabPages.Clear();
        AddTab("POS sales", "RetailSales", new[] { "SALE", "CUSTOMER", "CASHIER", "PAYMENT", "SUBTOTAL", "DISCOUNT", "TAX", "TOTAL", "DATE" }, SalesAction, null, IsTech);
        AddTab("Buybacks", "Buybacks", new[] { "BUYBACK", "CUSTOMER", "PART", "SERIAL", "CONDITION", "VALUE", "PAYOUT", "TESTED", "DATE" }, BuybackAction, null, IsTech);
<<<<<<< HEAD
        AddTab("Repair tickets", "Repairs", new[] { "TICKET", "CUSTOMER", "DEVICE", "SYMPTOMS", "TECHNICIAN", "STATUS", "APPROVAL", "ESTIMATE", "TOTAL", "OPENED", "DUE" }, IntakeAction, DiagnoseAction, false);
        AddTab("Customers and devices", "Customers", new[] { "CUSTOMER ID", "NAME", "EMAIL", "PHONE", "STORE CREDIT", "DEVICE COUNT", "PURCHASES", "REPAIRS" }, CustomerAction, DeviceAction, IsTech);
        AddTab("Suppliers and stock", "Stock", new[] { "SKU", "PART", "CONDITION", "COST", "RETAIL", "QTY", "REORDER AT", "LOCATION", "SUPPLIER" }, RestockAction, ManageSupplierAction, !IsManager);
        AddTab("Dashboard and reports", "Reports", new[] { "METRIC", "VALUE", "DETAIL" }, ExportReport, null, false);
        AddTab("Recent purchases", "RecentPurchases", new[]
        {
            "SALE ID", "SOLD AT", "CUSTOMER", "SKU", "PRODUCT", "QTY", "SERIAL NUMBER",
            "UNIT PRICE", "LINE TOTAL", "SUBTOTAL", "DISCOUNT", "TAX", "SALE TOTAL",
            "PAYMENT METHOD", "CASHIER", "WARRANTY THROUGH"
        }, () => { }, null, true);
=======
        AddTab("Repair tickets", "Repairs", new[] { "TICKET", "CUSTOMER", "DEVICE", "SYMPTOMS", "TECHNICIAN", "STATUS", "APPROVAL", "ESTIMATE", "TOTAL", "OPENED" }, IntakeAction, DiagnoseAction, false);
        AddTab("Customers and devices", "Customers", new[] { "CUSTOMER ID", "NAME", "EMAIL", "PHONE", "STORE CREDIT", "DEVICE COUNT", "PURCHASES", "REPAIRS" }, CustomerAction, DeviceAction, IsTech);
        AddTab("Suppliers and stock", "Stock", new[] { "SKU", "PART", "CONDITION", "COST", "RETAIL", "QTY", "REORDER AT", "LOCATION", "SUPPLIER" }, RestockAction, ManageSupplierAction, !IsManager);
        AddTab("Dashboard and reports", "Reports", new[] { "METRIC", "VALUE", "DETAIL" }, ExportReport, null, false);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        tabs.SelectedIndexChanged += (_, _) => RefreshAll();
        FormClosed += async (_, _) =>
        {
            try { await CheckFix.Services.CheckFixManager.SaveCurrentIfPersistentAsync(); }
            catch (Exception ex) { MessageBox.Show(this, "Shop records could not be saved to MySQL.\n\n" + ex.Message, "Database save failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        };
        if (initialTab >= 0 && initialTab < tabs.TabPages.Count) tabs.SelectedIndex = initialTab;
        NeumorphicTheme.Apply(tabs);
        RefreshAll();
    }

    private bool IsManager => user.Role == "Admin / Shop Manager";
    private bool IsTech => user.Role == "Technician";

    private void AddTab(string title, string key, string[] columns, Action primary, Action? secondary, bool hidePrimary)
    {
        var page = new TabPage(title) { BackColor = Color.FromArgb(243, 246, 250), Padding = new Padding(14) };
        var heading = new Label { Text = title, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(29,45,67), Location = new Point(18, 16), AutoSize = true };
        var hint = new Label { Text = "CheckFix retail and service workspace", ForeColor = Color.FromArgb(105,121,142), Location = new Point(20, 52), AutoSize = true };
        var grid = new DataGridView { Location = new Point(18, 150), Anchor = AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right, Size = new Size(1190, 560), ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, ColumnHeadersHeight = 36, EnableHeadersVisualStyles = false };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232,238,246); grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(44,61,82);
        foreach (var col in columns) grid.Columns.Add(col.Replace(" ",""), col);
        var primaryButton = new NeumorphicButton { Text = ButtonTitle(key), Location = new Point(18, 92), Size = new Size(210, 40), Visible = !hidePrimary };
        primaryButton.Click += (_, _) => { primary(); RefreshAll(); };
        page.Controls.AddRange(new Control[] { heading, hint, primaryButton, grid });
        if (secondary != null)
        {
            var b = new NeumorphicButton { Text = key == "Repairs" ? "Record diagnostics / update job" : "Manage suppliers", Location = new Point(238, 92), Size = new Size(260, 40), Visible = key == "Repairs" || IsManager };
            b.Click += (_, _) => { secondary(); RefreshAll(); }; page.Controls.Add(b);
        }
        if (key == "Repairs")
        {
            var closeJob = new NeumorphicButton { Text = IsTech ? "Complete / quality check" : "Approve quote / invoice", Location = new Point(510, 92), Size = new Size(240, 40) };
            closeJob.Click += (_, _) => { if (IsTech) CompleteRepair(); else ApproveOrInvoice(); RefreshAll(); };
            page.Controls.Add(closeJob);
<<<<<<< HEAD
            var printJob = new NeumorphicButton { Text = "Print job sheet", Location = new Point(764, 92), Size = new Size(170, 40) };
            printJob.Click += (_, _) => PrintRepairJobSheet();
            page.Controls.Add(printJob);
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        }
        if (key == "Stock" && IsManager)
        {
            var rules = new NeumorphicButton { Text = "Pricing and shop policies", Location = new Point(770, 92), Size = new Size(220, 40) };
            rules.Click += (_, _) => { EditShopPolicies(); RefreshAll(); };
            page.Controls.Add(rules);
        }
        if (key == "Stock")
        {
<<<<<<< HEAD
            stockSearch = new TextBox
            {
                Location = new Point(510, 98),
                Size = new Size(235, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                PlaceholderText = "Search SKU, part, supplier..."
            };
            stockSearch.TextChanged += (_, _) => RefreshStock();
            page.Controls.Add(stockSearch);
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            var history = new NeumorphicButton { Text = "Restock history", Location = new Point(1000, 92), Size = new Size(180, 40) };
            history.Click += (_, _) => ShowRestockHistory(); page.Controls.Add(history);
        }
        if (key == "Reports")
        {
            reportFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), Location = new Point(245, 99), Width = 145 };
            reportTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Location = new Point(430, 99), Width = 145 };
            var fromLabel = new Label { Text = "From", Location = new Point(245, 78), AutoSize = true };
            var toLabel = new Label { Text = "Through", Location = new Point(430, 78), AutoSize = true };
            reportFrom.ValueChanged += (_, _) => RefreshReports(); reportTo.ValueChanged += (_, _) => RefreshReports();
            page.Controls.AddRange(new Control[] { fromLabel, reportFrom, toLabel, reportTo });
        }
        if (key == "Customers")
        {
            grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) ShowCustomerHistory(); };
            hint.Text = "Double-click a customer to review purchases, devices, buybacks, and repairs.";
        }
        if (key == "RetailSales") grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            string saleId = Convert.ToString(grid.Rows[e.RowIndex].Cells[0].Value) ?? "";
            RetailSale? sale = ShopStore.Sales.FirstOrDefault(x => x.SaleId == saleId);
            if (sale != null) ReceiptPrinter.ShowRetailReceipt(this, sale);
        };
<<<<<<< HEAD
        if (key == "RecentPurchases")
        {
            hint.Text = "Itemized details for the latest 30 POS sales, newest first. Double-click any item or select it to reprint the full sale receipt.";
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            int[] widths = { 110, 145, 155, 95, 190, 55, 150, 100, 110, 110, 100, 95, 110, 120, 130, 140 };
            for (int i = 0; i < Math.Min(widths.Length, grid.Columns.Count); i++)
                grid.Columns[i].Width = widths[i];
            var reprint = new NeumorphicButton { Text = "Reprint selected receipt", Location = new Point(18, 92), Size = new Size(220, 40) };
            reprint.Click += (_, _) => ReprintSelectedPurchase();
            page.Controls.Add(reprint);
            grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) ReprintSelectedPurchase();
            };
        }
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        if (key == "Buybacks") grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            string id = Convert.ToString(grid.Rows[e.RowIndex].Cells[0].Value) ?? "";
            BuybackTransaction? transaction = ShopStore.Buybacks.FirstOrDefault(x => x.BuybackId == id);
            if (transaction != null) ReceiptPrinter.ShowBuybackReceipt(this, transaction);
        };
        if (key == "Repairs") grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            string id = Convert.ToString(grid.Rows[e.RowIndex].Cells[0].Value) ?? "";
            RepairTicket? ticket = ShopStore.Repairs.FirstOrDefault(x => x.TicketId == id);
            if (ticket?.PaymentComplete == true) ReceiptPrinter.ShowRepairReceipt(this, ticket);
        };
        grids[key] = grid; tabs.TabPages.Add(page);
    }

    private static string ButtonTitle(string key) => key switch { "RetailSales" => "New POS sale", "Buybacks" => "Evaluate trade-in / buyback", "Repairs" => "Create repair intake ticket", "Customers" => "Register customer", "Stock" => "Receive supplier restock", "Reports" => "Export report CSV", _ => "Add" };

    private void RefreshAll()
    {
        Rows("RetailSales").Clear();
        foreach (var sale in ShopStore.Sales.OrderByDescending(x => x.SoldAt)) Rows("RetailSales").Add(sale.SaleId, ShopStore.Customer(sale.CustomerId)?.Name ?? "", sale.Cashier, sale.PaymentMethod, sale.Subtotal.ToString("C"), sale.Discount.ToString("C"), sale.Tax.ToString("C"), sale.Total.ToString("C"), sale.SoldAt.ToString("g"));
<<<<<<< HEAD
        Rows("RecentPurchases").Clear();
        foreach (RetailSale sale in ShopStore.Sales.OrderByDescending(x => x.SoldAt).Take(30))
        {
            string customer = ShopStore.Customer(sale.CustomerId)?.Name ?? "Unknown customer";
            foreach (SaleItem item in sale.Items)
            {
                string productName = CheckFixStore.FindPart(item.Sku)?.Name ?? item.Sku;
                Rows("RecentPurchases").Add(sale.SaleId, sale.SoldAt.ToString("g"), customer, item.Sku, productName,
                    item.Quantity, item.SerialNumber, item.UnitPrice.ToString("C2"), item.LineTotal.ToString("C2"),
                    sale.Subtotal.ToString("C2"), sale.Discount.ToString("C2"), sale.Tax.ToString("C2"), sale.Total.ToString("C2"),
                    sale.PaymentMethod, sale.Cashier, string.IsNullOrWhiteSpace(item.WarrantyExpires) ? "Not recorded" : item.WarrantyExpires);
            }
        }
        Rows("Buybacks").Clear();
        foreach (var buyback in ShopStore.Buybacks.OrderByDescending(x => x.BoughtAt)) foreach (var item in buyback.Items) Rows("Buybacks").Add(buyback.BuybackId, ShopStore.Customer(buyback.CustomerId)?.Name ?? "", item.Name, item.SerialNumber, item.Condition, item.Value.ToString("C"), buyback.PayoutType, item.Tested ? "Yes" : "No", buyback.BoughtAt.ToString("g"));
        Rows("Repairs").Clear();
        foreach (var t in ShopStore.Repairs.Where(x => !IsTech || x.Technician.Equals(user.DisplayName, StringComparison.OrdinalIgnoreCase)).OrderByDescending(x => x.CreatedAt)) Rows("Repairs").Add(t.TicketId, ShopStore.Customer(t.CustomerId)?.Name ?? "", DeviceLabel(t.DeviceId), t.Symptoms, t.Technician, t.Status, t.ApprovalStatus, t.ApprovedEstimate.ToString("C"), t.Total.ToString("C"), t.CreatedAt.ToString("g"), t.DueDate?.ToString("d") ?? "Unscheduled");
        Rows("Customers").Clear();
        foreach (var c in ShopStore.Customers) Rows("Customers").Add(c.CustomerId, c.Name, c.Email, c.Phone, c.StoreCredit.ToString("C"), ShopStore.Devices.Count(d => d.CustomerId == c.CustomerId), ShopStore.Sales.Count(s => s.CustomerId == c.CustomerId), ShopStore.Repairs.Count(t => t.CustomerId == c.CustomerId));
        RefreshStock();
        RefreshReports();
    }

    private void RefreshStock()
    {
        if (!grids.ContainsKey("Stock")) return;
        Rows("Stock").Clear();
        string query = stockSearch?.Text.Trim() ?? "";
        foreach (var p in CheckFixStore.Parts)
        {
            var latest = ShopStore.StockMovements.Where(m => m.Sku == p.AssetTag && m.Type == "Supplier Restock").OrderByDescending(m => m.RecordedAt).FirstOrDefault();
            string supplier = latest == null ? "—" : ShopStore.Suppliers.FirstOrDefault(s => s.SupplierId == latest.Reference)?.Name ?? latest.Reference;
            if (query.Length > 0 && !new[] { p.AssetTag, p.Name, p.Condition, p.Location, p.Category, supplier }
                .Any(value => value.Contains(query, StringComparison.OrdinalIgnoreCase))) continue;
            Rows("Stock").Add(p.AssetTag,p.Name,p.Condition,p.Cost.ToString("C"),p.RetailPrice.ToString("C"),p.Quantity,p.ReorderThreshold,p.Location,supplier);
        }
    }

    private DataGridViewRowCollection Rows(string key) => grids[key].Rows;

    private void ReprintSelectedPurchase()
    {
        DataGridViewRow? row = grids["RecentPurchases"].CurrentRow;
        if (row == null)
        {
            Warn("Select a purchase first.");
            return;
        }
        string saleId = Convert.ToString(row.Cells[0].Value) ?? "";
        RetailSale? sale = ShopStore.Sales.FirstOrDefault(item => item.SaleId == saleId);
        if (sale != null) ReceiptPrinter.ShowRetailReceipt(this, sale);
    }

=======
        Rows("Buybacks").Clear();
        foreach (var buyback in ShopStore.Buybacks.OrderByDescending(x => x.BoughtAt)) foreach (var item in buyback.Items) Rows("Buybacks").Add(buyback.BuybackId, ShopStore.Customer(buyback.CustomerId)?.Name ?? "", item.Name, item.SerialNumber, item.Condition, item.Value.ToString("C"), buyback.PayoutType, item.Tested ? "Yes" : "No", buyback.BoughtAt.ToString("g"));
        Rows("Repairs").Clear();
        foreach (var t in ShopStore.Repairs.Where(x => !IsTech || x.Technician.Equals(user.DisplayName, StringComparison.OrdinalIgnoreCase)).OrderByDescending(x => x.CreatedAt)) Rows("Repairs").Add(t.TicketId, ShopStore.Customer(t.CustomerId)?.Name ?? "", DeviceLabel(t.DeviceId), t.Symptoms, t.Technician, t.Status, t.ApprovalStatus, t.ApprovedEstimate.ToString("C"), t.Total.ToString("C"), t.CreatedAt.ToString("g"));
        Rows("Customers").Clear();
        foreach (var c in ShopStore.Customers) Rows("Customers").Add(c.CustomerId, c.Name, c.Email, c.Phone, c.StoreCredit.ToString("C"), ShopStore.Devices.Count(d => d.CustomerId == c.CustomerId), ShopStore.Sales.Count(s => s.CustomerId == c.CustomerId), ShopStore.Repairs.Count(t => t.CustomerId == c.CustomerId));
        Rows("Stock").Clear();
        foreach (var p in CheckFixStore.Parts)
        {
            var latest = ShopStore.StockMovements.Where(m => m.Sku == p.AssetTag && m.Type == "Supplier Restock").OrderByDescending(m => m.RecordedAt).FirstOrDefault();
            Rows("Stock").Add(p.AssetTag,p.Name,p.Condition,p.Cost.ToString("C"),p.RetailPrice.ToString("C"),p.Quantity,p.ReorderThreshold,p.Location, latest == null ? "—" : ShopStore.Suppliers.FirstOrDefault(s => s.SupplierId == latest.Reference)?.Name ?? latest.Reference);
        }
        RefreshReports();
    }

    private DataGridViewRowCollection Rows(string key) => grids[key].Rows;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private void Metric(string a,string b,string c) => grids["Reports"].Rows.Add(a,b,c);
    private void RefreshReports()
    {
        if (!grids.ContainsKey("Reports")) return;
        Rows("Reports").Clear();
        DateTime from = reportFrom?.Value.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        DateTime through = (reportTo?.Value.Date ?? DateTime.Today).AddDays(1).AddTicks(-1);
        if (through < from) { Metric("Date range", "Invalid", "Choose an end date on or after the start date."); return; }
        RetailSale[] sales = ShopStore.Sales.Where(x => x.SoldAt >= from && x.SoldAt <= through).ToArray();
        BuybackTransaction[] buybacks = ShopStore.Buybacks.Where(x => x.BoughtAt >= from && x.BoughtAt <= through).ToArray();
        RepairTicket[] opened = ShopStore.Repairs.Where(x => x.CreatedAt >= from && x.CreatedAt <= through).ToArray();
        RepairTicket[] completed = ShopStore.Repairs.Where(x => x.CompletedAt >= from && x.CompletedAt <= through).ToArray();
        decimal cost = sales.Sum(s => s.Items.Sum(i => (i.UnitCost > 0 ? i.UnitCost : CheckFixStore.FindPart(i.Sku)?.Cost ?? 0m) * i.Quantity));
        Metric("Reporting period", $"{from:d} – {through:d}", "Sales and buybacks by transaction date; repairs by opened/completed date");
        Metric("Retail sales revenue", sales.Sum(s => s.Total).ToString("C"), $"{sales.Length} transactions");
        Metric("Estimated gross profit", (sales.Sum(s => s.Subtotal - s.Discount) - cost).ToString("C"), "Sales before tax less saved unit cost; legacy items may use current catalog cost");
<<<<<<< HEAD
        AddSalesTrend(sales, from, through);
        AddBuybackTrend(buybacks, from, through);
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        Metric("Average sale value", (sales.Length == 0 ? 0 : sales.Average(s => s.Total)).ToString("C"), "For selected reporting period");
        var topSku = sales.SelectMany(s => s.Items).GroupBy(i => i.Sku).OrderByDescending(g => g.Sum(i => i.Quantity)).FirstOrDefault();
        Metric("Top selling SKU", topSku?.Key ?? "—", topSku == null ? "No sales in this period" : $"{topSku.Sum(i => i.Quantity)} units");
        Metric("Buyback payouts", buybacks.Sum(b => b.TotalValue).ToString("C"), $"{buybacks.Length} transactions; cash {buybacks.Where(b => b.PayoutType == "Cash").Sum(b => b.TotalValue):C}, store credit {buybacks.Where(b => b.PayoutType == "Store Credit").Sum(b => b.TotalValue):C}");
        Metric("Repairs opened", opened.Length.ToString(), string.Join(", ", opened.GroupBy(r => r.Status).Select(g => $"{g.Key}: {g.Count()}")));
        Metric("Repairs completed", completed.Length.ToString(), $"Service revenue {completed.Sum(r => r.AmountPaid):C}");
        var turnaround = completed.Where(r => r.CompletedAt.HasValue).Select(r => (r.CompletedAt!.Value - r.CreatedAt).TotalHours).ToArray();
        Metric("Average repair turnaround", turnaround.Length == 0 ? "—" : TimeSpan.FromHours(turnaround.Average()).TotalDays.ToString("0.0") + " days", "Based on completed tickets in period");
        Metric("Open technician workload", ShopStore.Repairs.Where(r => r.Status is not ("Completed" or "Cancelled")).GroupBy(r => r.Technician).OrderBy(g => g.Key).Select(g => $"{g.Key}: {g.Count()}").DefaultIfEmpty("No open work").Aggregate((a,b) => a + "; " + b), "Current open tickets");
<<<<<<< HEAD
        EquipmentItem[] inventory = CheckFixStore.Parts.ToArray();
        Metric("Inventory stock valuation", inventory.Sum(p => p.Quantity * p.Cost).ToString("C"), $"Retail value {inventory.Sum(p => p.Quantity * p.RetailPrice):C}; {inventory.Sum(p => p.Quantity)} units on hand");
        EquipmentItem[] lowStock = CheckFixStore.Parts.Where(p => p.Quantity <= p.ReorderThreshold).OrderBy(p => p.Quantity).ToArray();
        Metric("Low-stock alerts", lowStock.Length.ToString(), lowStock.Length == 0
            ? "All parts are above their reorder points"
            : string.Join("; ", lowStock.Select(p => $"{p.AssetTag} {p.Name}: {p.Quantity} on hand, reorder at {p.ReorderThreshold}")));
        RepairTicket[] activeRepairs = ShopStore.Repairs.Where(r => r.Status is not ("Completed" or "Cancelled")).ToArray();
        RepairTicket[] overdueRepairs = activeRepairs.Where(r => r.DueDate.HasValue && r.DueDate.Value.Date < DateTime.Today).ToArray();
        RepairTicket[] pendingQuotes = activeRepairs.Where(r => r.ApprovalStatus == "Pending Approval").ToArray();
        int allocatedUnits = activeRepairs.Where(r => r.PartsAllocated).SelectMany(r => r.PartsUsed).Sum(p => p.Quantity);
        Metric("Overdue repair tickets", overdueRepairs.Length.ToString(), overdueRepairs.Length == 0 ? "No overdue repair jobs" : string.Join(", ", overdueRepairs.Select(r => $"{r.TicketId} due {r.DueDate:d}")));
        Metric("Pending customer quote approvals", pendingQuotes.Length.ToString(), pendingQuotes.Length == 0 ? "No quotes awaiting approval" : string.Join(", ", pendingQuotes.Select(r => r.TicketId)));
        Metric("Parts allocated to active repairs", allocatedUnits.ToString(), $"Across {activeRepairs.Count(r => r.PartsAllocated)} active ticket(s)");
        Metric("Waiting for parts", ShopStore.Repairs.Count(r => r.Status == "Waiting for Parts").ToString(), "Approved jobs not yet allocated");
        Metric("Ready for pickup", ShopStore.Repairs.Count(r => r.Status == "Ready for Pickup").ToString(), "Repairs awaiting final payment and release");
    }

    private void AddSalesTrend(IEnumerable<RetailSale> sales, DateTime from, DateTime through)
    {
        bool monthly = (through.Date - from.Date).TotalDays > 31;
        var groups = sales.GroupBy(s => monthly ? new DateTime(s.SoldAt.Year, s.SoldAt.Month, 1) : s.SoldAt.Date).OrderBy(g => g.Key);
        foreach (var group in groups)
            Metric(monthly ? $"Sales {group.Key:yyyy-MM}" : $"Sales {group.Key:yyyy-MM-dd}", group.Sum(s => s.Total).ToString("C"), $"{group.Count()} transaction(s)");
    }

    private void AddBuybackTrend(IEnumerable<BuybackTransaction> buybacks, DateTime from, DateTime through)
    {
        bool monthly = (through.Date - from.Date).TotalDays > 31;
        var groups = buybacks.GroupBy(b => monthly ? new DateTime(b.BoughtAt.Year, b.BoughtAt.Month, 1) : b.BoughtAt.Date).OrderBy(g => g.Key);
        foreach (var group in groups)
            Metric(monthly ? $"Buybacks {group.Key:yyyy-MM}" : $"Buybacks {group.Key:yyyy-MM-dd}", group.Sum(b => b.TotalValue).ToString("C"), $"{group.Count()} transaction(s); cash {group.Where(b => b.PayoutType == "Cash").Sum(b => b.TotalValue):C}; store credit {group.Where(b => b.PayoutType == "Store Credit").Sum(b => b.TotalValue):C}");
    }
=======
        Metric("Low-stock alerts", CheckFixStore.Parts.Count(p => p.Quantity <= p.ReorderThreshold).ToString(), string.Join(", ", CheckFixStore.Parts.Where(p => p.Quantity <= p.ReorderThreshold).Select(p => p.AssetTag)));
        Metric("Waiting for parts", ShopStore.Repairs.Count(r => r.Status == "Waiting for Parts").ToString(), "Approved jobs not yet allocated");
        Metric("Ready for pickup", ShopStore.Repairs.Count(r => r.Status == "Ready for Pickup").ToString(), "Repairs awaiting final payment and release");
    }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private string DeviceLabel(string id) { var d=ShopStore.Devices.FirstOrDefault(x=>x.DeviceId==id); return d==null?"—":$"{d.Make} {d.Model} ({d.SerialNumber})"; }

    private void SalesAction()
    {
        if (ShopStore.Customers.Count==0) { Warn("Register a customer first."); return; }
        using PosSaleEntryForm dialog = new();
        if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        string customerId=dialog.CustomerId;
        var cart=dialog.Cart;
        if(cart.Count==0)return;
        decimal subtotal=cart.Sum(line=>line.Part.RetailPrice*line.Quantity);
        decimal discount=dialog.Discount;string method=dialog.PaymentMethod;
        if(discount<0||discount>subtotal){Warn("Discount is outside the cart subtotal.");return;}
        decimal tax=decimal.Round((subtotal-discount)*ShopStore.TaxRate,2);decimal total=subtotal-discount+tax;ShopCustomer customer=ShopStore.Customer(customerId)!;
        if(method=="Store Credit"&&customer.StoreCredit<total){Warn("Customer store credit is insufficient.");return;}
        if(method=="Store Credit")customer.StoreCredit-=total;
        string id=ShopStore.NextId("S-",ShopStore.Sales.Select(s=>s.SaleId));var sale=new RetailSale(id,customerId,user.DisplayName,method,subtotal,discount,tax,DateTime.Now);
        foreach(var line in cart)
        {
            int warrantyMonths=WarrantyMonths(line.Part.WarrantyExpiry);string warranty=warrantyMonths>0?DateTime.Today.AddMonths(warrantyMonths).ToString("yyyy-MM-dd"):line.Part.WarrantyExpiry;
            foreach(string serial in line.Serials)
                sale.Items.Add(new(ShopStore.NextId("SI-",ShopStore.Sales.SelectMany(s=>s.Items).Concat(sale.Items).Select(i=>i.SaleItemId)),id,line.Part.AssetTag,serial,1,line.Part.RetailPrice,warranty){UnitCost=line.Part.Cost});
            line.Part.Quantity-=line.Quantity;line.Part.SerialNumber=RemoveSerials(line.Part.SerialNumber,line.Serials);RecordStock(line.Part,"Retail Sale",-line.Quantity,id);
        }
        ShopStore.Sales.Add(sale);
        string lines=string.Join(Environment.NewLine,cart.Select(line=>$"{line.Part.Name} × {line.Quantity}  {(line.Part.RetailPrice*line.Quantity):C}"));
        string warrantyLines=string.Join(Environment.NewLine,sale.Items.Select(i=>$"{i.Sku}  SN {i.SerialNumber}  Warranty through {i.WarrantyExpires}"));
        MessageBox.Show(this,$"CheckFix Retail Receipt\nSale: {id}\nCustomer: {customer.Name}\n\n{lines}\n\nSubtotal: {subtotal:C}\nDiscount: {discount:C}\nTax: {tax:C}\nTOTAL: {sale.Total:C}\nPayment: {method}\n\n{warrantyLines}","Sale complete",MessageBoxButtons.OK,MessageBoxIcon.Information);
        ReceiptPrinter.ShowRetailReceipt(this, sale);
    }

    private static string RemoveSerials(string serialList, IEnumerable<string> sold)
    {
        HashSet<string> removed=new(sold,StringComparer.OrdinalIgnoreCase);
        return string.Join(Environment.NewLine,serialList.Split(new[]{'\r','\n',',',';'},StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries).Where(s=>!removed.Contains(s)));
    }

    private void BuybackAction()
    {
        if(!ShowEntry("Buyback / trade-in",new EntryField("customer","Customer account — Person selling or trading in the component.","choice",ShopStore.Customers.Select(c=>$"{c.CustomerId} — {c.Name}").ToArray()),new EntryField("name","Component name — Product name used on the intake record.","text"),new EntryField("category","Component category — Choose the closest PC part type.","choice",new[]{"CPU","GPU","RAM","Motherboard","Storage","PSU","Case","Peripherals","Other"}),new EntryField("serial","Serial number — Unique manufacturer or product identifier, when present.","text"),new EntryField("condition","Condition grade — Select the inspected physical and working condition.","choice",new[]{"Open Box","Refurbished","Used/Tested","For Parts/Defective"}),new EntryField("value","Agreed buyback value — Amount paid or credited for this component.","decimal",Minimum:0,Maximum:100000000,Initial:"0"),new EntryField("payout","Payout type — Choose cash or store credit for the customer.","choice",new[]{"Cash","Store Credit"}),new EntryField("tested","Tested and verified working — Check only after completing a functional test.","check")))return;
        string customerId=EntryValue("customer").Split(' ')[0];string name=EntryValue("name");string category=EntryValue("category");string serial=EntryValue("serial");string condition=EntryValue("condition");decimal value=EntryDecimal("value");string payout=EntryValue("payout");bool tested=EntryBool("tested");
<<<<<<< HEAD
        if(string.IsNullOrWhiteSpace(name)||string.IsNullOrWhiteSpace(category)||string.IsNullOrWhiteSpace(serial)||value<=0||payout is not ("Cash" or "Store Credit")||ShopStore.Customer(customerId)==null) {Warn("Choose a valid customer and payout, complete the item details, and enter a positive buyback value.");return;}
        string id=ShopStore.NextId("BB-",ShopStore.Buybacks.Select(b=>b.BuybackId)); var b=new BuybackTransaction(id,customerId,user.DisplayName,value,payout,DateTime.Now); b.Items.Add(new(ShopStore.NextId("BBI-",ShopStore.Buybacks.SelectMany(x=>x.Items).Select(i=>i.ItemId)),id,name,category,serial,condition,value,tested)); ShopStore.Buybacks.Add(b);
        var customer=ShopStore.Customer(customerId)!; if(payout=="Store Credit") customer.StoreCredit+=value;
        if(tested && condition!="For Parts/Defective") { string sku=ShopStore.NextId(category.ToUpperInvariant()+"-",CheckFixStore.Parts.Select(p=>p.AssetTag)); var part=new EquipmentItem(sku,name,"Customer buyback; tested before sale",category,"Customer buyback",name,serial,DateTime.Today,value,"No warranty stated","Buyback intake",condition,"In Stock",1); part.RetailPrice=decimal.Round(value*(1m+ShopStore.DefaultMarkupRate),2); part.ReorderThreshold=ShopStore.LowStockThreshold; CheckFixStore.Parts.Add(part); RecordStock(part,"Tested Buyback",1,id); }
=======
        if(string.IsNullOrWhiteSpace(name)||string.IsNullOrWhiteSpace(category)||string.IsNullOrWhiteSpace(serial)||value<=0||payout=="") {Warn("Complete all buyback fields and enter a positive value.");return;}
        string id=ShopStore.NextId("BB-",ShopStore.Buybacks.Select(b=>b.BuybackId)); var b=new BuybackTransaction(id,customerId,user.DisplayName,value,payout,DateTime.Now); b.Items.Add(new(ShopStore.NextId("BBI-",ShopStore.Buybacks.SelectMany(x=>x.Items).Select(i=>i.ItemId)),id,name,category,serial,condition,value,tested)); ShopStore.Buybacks.Add(b);
        var customer=ShopStore.Customer(customerId)!; if(payout=="Store Credit") customer.StoreCredit+=value;
        if(tested && condition!="For Parts/Defective") { string sku=ShopStore.NextId(category.ToUpperInvariant()+"-",CheckFixStore.Parts.Select(p=>p.AssetTag)); var part=new EquipmentItem(sku,name,"Customer buyback; tested before sale",category,"Customer buyback",name,serial,DateTime.Today,value,"No warranty stated","Buyback intake",condition,"In Stock",1); part.RetailPrice=decimal.Round(value*1.25m,2); part.ReorderThreshold=ShopStore.LowStockThreshold; CheckFixStore.Parts.Add(part); RecordStock(part,"Tested Buyback",1,id); }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        MessageBox.Show(this,$"Buyback receipt {id}\n{name}\nSerial: {serial}\nCondition: {condition}\nValue: {value:C}\nPayout: {payout}\nInventory added: {(tested?"Yes":"No, pending test")}","Buyback recorded",MessageBoxButtons.OK,MessageBoxIcon.Information);
        ReceiptPrinter.ShowBuybackReceipt(this,b);
    }

    private void IntakeAction()
    {
        string[] technicians=CheckFixStore.Users.Where(u=>u.IsActive&&u.Role=="Technician").Select(u=>$"{u.UserId} — {u.DisplayName}").Append("Unassigned — assign later").ToArray();
<<<<<<< HEAD
        if(!ShowEntry("Repair intake ticket",new EntryField("customer","Customer account — Select the owner of the device being brought in for service.","choice",ShopStore.Customers.Select(c=>$"{c.CustomerId} — {c.Name}").ToArray()),new EntryField("type","Device type — Identify whether this is a desktop, laptop, workstation, or other device.","choice",new[]{"Desktop PC","Laptop","Workstation","Other"}),new EntryField("make","Make (manufacturer) — Enter the company that built the device, such as Dell, HP, Lenovo, ASUS, Acer, or Apple.","text"),new EntryField("model","Model name or number — Enter the specific product name or model code, such as ThinkPad T14 or Dell OptiPlex 7090.","text"),new EntryField("serial","Serial number — Enter the unique device identifier from its label or settings; use Unknown if it cannot be found.","text",Initial:"Unknown"),new EntryField("specs","Hardware specifications — Record known processor, memory, storage, graphics, or operating-system details.","multiline"),new EntryField("symptoms","Customer-reported symptoms — Describe what is not working and when the problem occurs, using the customer’s own explanation when possible.","multiline"),new EntryField("condition","Physical condition at intake — Note visible scratches, cracks, dents, missing keys, liquid damage, or other existing damage before service.","text"),new EntryField("accessories","Accessories received with device — List every charger, power cable, adapter, case, or other item left with the shop.","text"),new EntryField("fee","Estimated diagnostic fee — Initial inspection charge in store currency; this is separate from any repair quote.","decimal",Minimum:0,Maximum:10000000,Initial:"0"),new EntryField("dueDate","Target completion date — Set the promised date used to flag overdue repair tickets.","date",Initial:DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")),new EntryField("technician","Assigned technician — Select the staff member responsible for diagnosis, or choose Unassigned to assign the ticket later.","choice",technicians)))return;
        string cust=EntryValue("customer").Split(' ')[0];string deviceType=EntryValue("type");string make=EntryValue("make");string model=EntryValue("model");string serial=EntryValue("serial");string specs=EntryValue("specs");string symptoms=EntryValue("symptoms");string condition=EntryValue("condition");string accessories=EntryValue("accessories");decimal fee=EntryDecimal("fee");DateTime dueDate=DateTime.TryParse(EntryValue("dueDate"),out DateTime parsedDueDate)?parsedDueDate.Date:DateTime.Today.AddDays(7);
        if(new[]{make,model,symptoms,condition}.Any(string.IsNullOrWhiteSpace)||fee<0){Warn("Complete required intake information.");return;}
        string assigned=EntryValue("technician").StartsWith("Unassigned",StringComparison.OrdinalIgnoreCase)?"Unassigned":EntryValue("technician").Split('—').LastOrDefault()?.Trim()??"Unassigned";
        string did=ShopStore.NextId("DEV-",ShopStore.Devices.Select(d=>d.DeviceId)); ShopStore.Devices.Add(new(did,cust,deviceType,make,model,serial,specs)); string tid=ShopStore.NextId("RT-",ShopStore.Repairs.Select(t=>t.TicketId)); var t=new RepairTicket(tid,cust,did,symptoms,condition,accessories,fee,assigned){DueDate=dueDate}; ShopStore.Repairs.Add(t);
=======
        if(!ShowEntry("Repair intake ticket",new EntryField("customer","Customer account — Select the owner of the device being brought in for service.","choice",ShopStore.Customers.Select(c=>$"{c.CustomerId} — {c.Name}").ToArray()),new EntryField("type","Device type — Identify whether this is a desktop, laptop, workstation, or other device.","choice",new[]{"Desktop PC","Laptop","Workstation","Other"}),new EntryField("make","Make (manufacturer) — Enter the company that built the device, such as Dell, HP, Lenovo, ASUS, Acer, or Apple.","text"),new EntryField("model","Model name or number — Enter the specific product name or model code, such as ThinkPad T14 or Dell OptiPlex 7090.","text"),new EntryField("serial","Serial number — Enter the unique device identifier from its label or settings; use Unknown if it cannot be found.","text",Initial:"Unknown"),new EntryField("specs","Hardware specifications — Record known processor, memory, storage, graphics, or operating-system details.","multiline"),new EntryField("symptoms","Customer-reported symptoms — Describe what is not working and when the problem occurs, using the customer’s own explanation when possible.","multiline"),new EntryField("condition","Physical condition at intake — Note visible scratches, cracks, dents, missing keys, liquid damage, or other existing damage before service.","text"),new EntryField("accessories","Accessories received with device — List every charger, power cable, adapter, case, or other item left with the shop.","text"),new EntryField("fee","Estimated diagnostic fee — Initial inspection charge in store currency; this is separate from any repair quote.","decimal",Minimum:0,Maximum:10000000,Initial:"0"),new EntryField("technician","Assigned technician — Select the staff member responsible for diagnosis, or choose Unassigned to assign the ticket later.","choice",technicians)))return;
        string cust=EntryValue("customer").Split(' ')[0];string deviceType=EntryValue("type");string make=EntryValue("make");string model=EntryValue("model");string serial=EntryValue("serial");string specs=EntryValue("specs");string symptoms=EntryValue("symptoms");string condition=EntryValue("condition");string accessories=EntryValue("accessories");decimal fee=EntryDecimal("fee");
        if(new[]{make,model,symptoms,condition}.Any(string.IsNullOrWhiteSpace)||fee<0){Warn("Complete required intake information.");return;}
        string assigned=EntryValue("technician").StartsWith("Unassigned",StringComparison.OrdinalIgnoreCase)?"Unassigned":EntryValue("technician").Split('—').LastOrDefault()?.Trim()??"Unassigned";
        string did=ShopStore.NextId("DEV-",ShopStore.Devices.Select(d=>d.DeviceId)); ShopStore.Devices.Add(new(did,cust,deviceType,make,model,serial,specs)); string tid=ShopStore.NextId("RT-",ShopStore.Repairs.Select(t=>t.TicketId)); var t=new RepairTicket(tid,cust,did,symptoms,condition,accessories,fee,assigned); ShopStore.Repairs.Add(t);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        MessageBox.Show(this,$"Repair intake receipt\nTicket: {tid}\nCustomer: {ShopStore.Customer(cust)!.Name}\nDevice: {make} {model}\nStatus: {t.Status}\nApproval: {t.ApprovalStatus}\nDiagnostic fee estimate: {fee:C}","Ticket created",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }

    private void DiagnoseAction()
    {
        var t=SelectedRepair(); if(t==null)return;
        if(IsTech)
        {
<<<<<<< HEAD
            if(t.Status is "Completed" or "Cancelled"){Warn("Completed or cancelled tickets cannot be changed.");return;}
            if(t.ApprovalStatus=="Approved"||t.PartsAllocated||t.Status is "Quality Testing" or "Ready for Pickup" or "Completed")
            { RecordRepairWork(t); return; }
            string available=string.Join(Environment.NewLine,CheckFixStore.Parts.Where(p=>p.Status!="Retired").Select(p=>$"{p.AssetTag} — {p.Name} (stock {p.Quantity})"));
            MessageBox.Show(this,string.IsNullOrWhiteSpace(available)?"No parts are in the catalog yet. You can enter findings and labor without requesting parts.":"Enter replacement part SKU and quantity, one per line, separated by a comma.\n\n"+available,"Available repair parts",MessageBoxButtons.OK,MessageBoxIcon.Information);
            string existingParts=string.Join(Environment.NewLine,t.RequestedParts.Select(p=>$"{p.Sku},{p.Quantity}"));
            if(!ShowEntry("Diagnostics and repair quote",new EntryField("findings","Diagnostic findings","multiline",Initial:t.Findings),new EntryField("hours","Estimated labor hours","decimal",Minimum:0,Maximum:1000,Initial:t.LaborHours.ToString()),new EntryField("rate","Labor rate per hour","decimal",Minimum:0,Maximum:1000000,Initial:ShopStore.DefaultLaborRate.ToString()),new EntryField("parts","Replacement parts — Enter SKU,quantity on each line. Leave blank when no replacement parts are needed.","multiline",Initial:existingParts),new EntryField("workNotes","Technician work notes — Add diagnostic steps or bench notes for this ticket.","multiline")))return;
            string findings=EntryValue("findings");if(string.IsNullOrWhiteSpace(findings)){Warn("Record diagnostic findings before preparing the quote.");return;}
            decimal hours=EntryDecimal("hours");decimal rate=EntryDecimal("rate");if(hours<0||rate<0){Warn("Labor hours and hourly rate cannot be negative.");return;}
            Dictionary<string,int> requested=new(StringComparer.OrdinalIgnoreCase);
            foreach(string row in EntryValue("parts").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
            {
                string[] columns=row.Split(',',2,StringSplitOptions.TrimEntries);
                if(columns.Length!=2||CheckFixStore.FindPart(columns[0]) is not EquipmentItem part||part.Status=="Retired"||!int.TryParse(columns[1],out int quantity)||quantity<1)
                {Warn($"Invalid replacement part line '{row}'. Use an existing SKU followed by a positive quantity, for example CPU-001,2.");return;}
                requested[part.AssetTag]=requested.GetValueOrDefault(part.AssetTag)+quantity;
            }
            decimal estimate=t.DiagnosticFee+(hours*rate)+requested.Sum(request=>(CheckFixStore.FindPart(request.Key)?.Cost??0m)*request.Value);
            t.Findings=findings;t.WorkNotes=AppendWorkNote(t.WorkNotes,EntryValue("workNotes"));t.LaborHours=hours;t.LaborRate=rate;
            t.RequestedParts.Clear();foreach(var request in requested)t.RequestedParts.Add(new(t.TicketId,request.Key,request.Value));
=======
            if(t.ApprovalStatus=="Approved"||t.PartsAllocated||t.Status is "Quality Testing" or "Ready for Pickup" or "Completed")
            { Warn("The approved repair quote is locked after customer approval. Record work and quality checks in the repair status flow."); return; }
            var available=CheckFixStore.Parts.Select(p=>$"{p.AssetTag} — {p.Name} (stock {p.Quantity})").Append("No replacement part").ToArray();
            if(!ShowEntry("Diagnostics and repair quote",new EntryField("findings","Diagnostic findings","multiline",Initial:t.Findings),new EntryField("hours","Estimated labor hours","decimal",Minimum:0,Maximum:1000,Initial:t.LaborHours.ToString()),new EntryField("rate","Labor rate per hour","decimal",Minimum:0,Maximum:1000000,Initial:ShopStore.DefaultLaborRate.ToString()),new EntryField("sku","Replacement part","choice",available,Initial:available.Last()),new EntryField("qty","Part quantity","number",Minimum:1,Maximum:1000,Initial:"1")))return;
            string findings=EntryValue("findings");if(string.IsNullOrWhiteSpace(findings))return;t.Findings=findings;
            decimal hours=EntryDecimal("hours");if(hours<0){Warn("Hours cannot be negative.");return;}t.LaborHours=hours;t.LaborRate=EntryDecimal("rate");decimal estimate=t.DiagnosticFee+t.LaborTotal;
            t.RequestedParts.Clear();
            string selection=EntryValue("sku");if(selection!="No replacement part"){string sku=selection.Split(' ')[0];var p=CheckFixStore.FindPart(sku);int qty=EntryInt("qty");if(p==null||qty<1){Warn("Choose a valid replacement part and quantity.");return;}t.RequestedParts.Add(new(t.TicketId,p.AssetTag,qty));estimate+=p.Cost*qty;}
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            t.ApprovedEstimate=estimate; t.ApprovalStatus="Pending Approval";t.QuoteApprovalBy="";t.QuoteApprovalAt=null;t.Status="Pending Approval";
            decimal requestedParts=t.RequestedParts.Sum(r=>(CheckFixStore.FindPart(r.Sku)?.Cost??0m)*r.Quantity);
            MessageBox.Show(this,$"Repair quote {t.TicketId}\nFindings: {t.Findings}\nParts: {requestedParts:C}\nLabor: {t.LaborTotal:C}\nDiagnostic fee: {t.DiagnosticFee:C}\nTotal estimate: {estimate:C}\nRecord the customer's decision before allocating parts or starting work.","Quote prepared",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        else RecordQuoteDecision(t);
    }

<<<<<<< HEAD
    private void RecordRepairWork(RepairTicket ticket)
    {
        if(ticket.ApprovalStatus!="Approved"){Warn("Obtain customer approval before logging repair work.");return;}
        if(ticket.RequestedParts.Count>0&&!ticket.PartsAllocated){Warn("The ticket is waiting for parts. Work can be logged after the approved parts are allocated.");return;}
        if(ticket.Status is not ("In Repair" or "Quality Testing")){Warn("This ticket is not in an active repair stage.");return;}
        if(!ShowEntry("Log repair bench work",new EntryField("notes","Technician notes — Record the work completed since the previous update.","multiline"),new EntryField("status","Job status","choice",new[]{"In Repair","Quality Testing"},Initial:ticket.Status)))return;
        string notes=EntryValue("notes");
        if(string.IsNullOrWhiteSpace(notes)){Warn("Enter a technician work note before saving this update.");return;}
        ticket.WorkNotes=AppendWorkNote(ticket.WorkNotes,notes);
        ticket.Status=EntryValue("status");
    }

    private string AppendWorkNote(string existing,string note)
    {
        if(string.IsNullOrWhiteSpace(note))return existing;
        string entry=$"[{DateTime.Now:g}] {user.DisplayName}: {note.Trim()}";
        return string.IsNullOrWhiteSpace(existing)?entry:existing+Environment.NewLine+Environment.NewLine+entry;
    }

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private void RecordQuoteDecision(RepairTicket ticket)
    {
        if(ticket.ApprovalStatus!="Pending Approval"){Warn("This ticket has no pending customer quote approval.");return;}
        if(!ShowEntry("Record customer quote decision",new EntryField("approver","Customer name confirming decision","text",Initial:ShopStore.Customer(ticket.CustomerId)?.Name),new EntryField("decision","Customer decision","choice",new[]{"Approved","Declined"}),new EntryField("channel","How was approval received?","choice",new[]{"In person","Phone","Email","Other"}),new EntryField("note","Approval note or reference","text")))return;
        string approver=EntryValue("approver").Trim(),decision=EntryValue("decision"),channel=EntryValue("channel");
        if(approver.Length==0){Warn("Record the customer who gave the quote decision.");return;}
        ticket.QuoteApprovalBy=approver;ticket.QuoteApprovalChannel=channel;ticket.QuoteApprovalNote=EntryValue("note");ticket.QuoteApprovalAt=DateTime.Now;ticket.ApprovalStatus=decision;
        if(decision=="Declined"){ticket.Status="Cancelled";return;}
        if(!TryAllocateRepairParts(ticket))
        {
            ticket.Status="Waiting for Parts";
            Warn("Customer approval was recorded. The ticket is waiting for enough stock; no inventory was deducted.");
            return;
        }
    }

    private bool TryAllocateRepairParts(RepairTicket ticket)
    {
        if(ticket.PartsAllocated)return true;
        foreach(var request in ticket.RequestedParts)
            if(CheckFixStore.FindPart(request.Sku) is not { } part || part.Quantity<request.Quantity)return false;
        foreach(var request in ticket.RequestedParts)
        {
            EquipmentItem part=CheckFixStore.FindPart(request.Sku)!;part.Quantity-=request.Quantity;
            ticket.PartsUsed.Add(new(ShopStore.NextId("RPU-",ShopStore.Repairs.SelectMany(x=>x.PartsUsed).Select(x=>x.Id)),ticket.TicketId,part.AssetTag,request.Quantity,part.Cost));
            RecordStock(part,"Repair Allocation",-request.Quantity,ticket.TicketId);
        }
        ticket.PartsAllocated=true;ticket.ApprovedEstimate=ticket.Total;ticket.Status="In Repair";return true;
    }

    private void AllocateWaitingRepairParts()
    {
        foreach(RepairTicket ticket in ShopStore.Repairs.Where(t=>t.Status=="Waiting for Parts"&&t.ApprovalStatus=="Approved"&&!t.PartsAllocated).ToList())
            TryAllocateRepairParts(ticket);
    }

    private void ApproveOrInvoice()
    {
        var t=SelectedRepair();if(t==null)return;
        if(t.Status=="Ready for Pickup")
        {
            if(!ShowEntry("Repair invoice payment",new EntryField("amount","Amount received","decimal",Minimum:0,Maximum:t.Total,Initial:t.Total.ToString(System.Globalization.CultureInfo.InvariantCulture)),new EntryField("method","Payment method","choice",new[]{"Cash","Card","Digital Wallet"})))return;
            decimal amount=EntryDecimal("amount");string method=EntryValue("method");
            if(amount!=t.Total){Warn($"The repair must be paid in full ({t.Total:C}) before release.");return;}
            t.AmountPaid=amount;t.PaymentMethod=method;t.PaidAt=DateTime.Now;t.PaymentComplete=true;t.Status="Completed";t.CompletedAt=DateTime.Now;
            t.InvoiceNumber=ShopStore.NextId("INV-",ShopStore.Repairs.Select(x=>x.InvoiceNumber).Where(x=>!string.IsNullOrWhiteSpace(x)));
            t.ServiceWarrantyExpires=DateTime.Today.AddMonths(ShopStore.ServiceWarrantyMonths).ToString("yyyy-MM-dd");
            MessageBox.Show(this,$"CheckFix Repair Invoice / Service Warranty Receipt\nInvoice: {t.InvoiceNumber}\nTicket: {t.TicketId}\nCustomer: {ShopStore.Customer(t.CustomerId)?.Name}\nDevice: {DeviceLabel(t.DeviceId)}\nParts: {t.PartsTotal:C}\nLabor: {t.LaborTotal:C}\nDiagnostics: {t.DiagnosticFee:C}\nTOTAL PAID: {t.AmountPaid:C}\nPayment: {t.PaymentMethod} at {t.PaidAt:g}\nTechnician: {t.Technician}\nCustomer approval: {t.QuoteApprovalBy} via {t.QuoteApprovalChannel}\nService warranty through: {t.ServiceWarrantyExpires}","Repair completed",MessageBoxButtons.OK,MessageBoxIcon.Information);
            ReceiptPrinter.ShowRepairReceipt(this,t);return;
        }
        RecordQuoteDecision(t);
    }

<<<<<<< HEAD
    private void PrintRepairJobSheet()
    {
        RepairTicket? ticket=SelectedRepair();
        if(ticket==null){Warn("Select a repair ticket first.");return;}
        ReceiptPrinter.ShowRepairJobSheet(this,ticket);
    }

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    private void CompleteRepair()
    {
        var t=SelectedRepair();if(t==null)return;if(t.ApprovalStatus!="Approved"){Warn("Obtain customer approval before completing repair work.");return;}
        if(t.RequestedParts.Count > 0 && !t.PartsAllocated){Warn("Requested repair parts are not allocated yet. The job remains waiting for stock.");return;}
        if(t.Status is not ("In Repair" or "Quality Testing")){Warn("Ticket must be In Repair or Quality Testing.");return;}
<<<<<<< HEAD
        if(!ShowEntry("Post-repair quality check",new EntryField("item","Test performed and result","text"),new EntryField("status","Next repair status","choice",new[]{"Quality Testing","Ready for Pickup"}),new EntryField("workNotes","Technician notes — Record repair or test observations.","multiline")))return;string item=EntryValue("item");if(string.IsNullOrWhiteSpace(item))return;t.TestChecklist.Add(item);t.WorkNotes=AppendWorkNote(t.WorkNotes,EntryValue("workNotes"));
=======
        if(!ShowEntry("Post-repair quality check",new EntryField("item","Test performed and result","text"),new EntryField("status","Next repair status","choice",new[]{"Quality Testing","Ready for Pickup"})))return;string item=EntryValue("item");if(string.IsNullOrWhiteSpace(item))return;t.TestChecklist.Add(item);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
        string next=EntryValue("status");t.Status=next;
        if(next=="Ready for Pickup")MessageBox.Show(this,$"Ready for pickup\nTicket {t.TicketId}\nQuote total {t.Total:C}\nTest logged: {item}\nCollect the recorded payment before final completion.","Repair ready",MessageBoxButtons.OK,MessageBoxIcon.Information);
    }

    private void CustomerAction()
    {
        if(!ShowEntry("Register customer",new EntryField("name","Customer name","text"),new EntryField("email","Email","text"),new EntryField("phone","Phone","text")))return;
        string name=EntryValue("name");if(string.IsNullOrWhiteSpace(name))return;ShopStore.Customers.Add(new(ShopStore.NextId("CUS-",ShopStore.Customers.Select(c=>c.CustomerId)),name,EntryValue("email"),EntryValue("phone")));
    }
    private void DeviceAction()
    {
        if(!ShowEntry("Register customer device",new EntryField("customer","Customer","choice",ShopStore.Customers.Select(c=>$"{c.CustomerId} — {c.Name}").ToArray()),new EntryField("type","Device type","choice",new[]{"Desktop PC","Laptop","Workstation","Other"}),new EntryField("make","Make","text"),new EntryField("model","Model","text"),new EntryField("serial","Serial number","text"),new EntryField("specs","Hardware specifications","multiline")))return;
        string cust=EntryValue("customer").Split(' ')[0];string make=EntryValue("make");string model=EntryValue("model");if(make==""||model=="")return;ShopStore.Devices.Add(new(ShopStore.NextId("DEV-",ShopStore.Devices.Select(d=>d.DeviceId)),cust,EntryValue("type"),make,model,EntryValue("serial"),EntryValue("specs")));
    }
    private void RestockAction()
    {
<<<<<<< HEAD
        EntryField[] fields =
        {
            new("sku", "Catalog part", "choice", CheckFixStore.Parts.Select(p => $"{p.AssetTag} — {p.Name}").ToArray()),
            new("supplier", "Supplier", "choice", ShopStore.Suppliers.Select(s => $"{s.SupplierId} — {s.Name}").ToArray()),
            new("qty", "Units received", "number", Minimum: 1, Maximum: 100000, Initial: "1"),
            new("retailPrice", "Current retail price per unit", "decimal", Minimum: 0, Maximum: 100000000,
                Initial: CheckFixStore.Parts.FirstOrDefault()?.RetailPrice.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0", ReadOnly: true),
            new("batchCost", "Estimated total supplier cost — Based on retail price and the shop markup. Replace this with the invoice total when available.", "decimal", Minimum: 0, Maximum: 100000000, Initial: "0"),
            new("unitCost", "Calculated supplier cost per unit — Delivery total divided by units received.", "decimal", Minimum: 0, Maximum: 100000000, Initial: "0", ReadOnly: true)
        };
        foreach (EntryField field in fields)
            if (field.Kind == "choice" && (field.Options == null || field.Options.Length == 0))
            { Warn($"No options are available for {field.Label}. Add the required record first."); return; }

        using EntryDialogForm dialog = new();
        dialog.Configure("Receive supplier restock", fields);
        bool updatingEstimate = false;
        bool supplierTotalWasEdited = false;
        void UpdateEstimate(bool updateBatchTotal)
        {
            string selectedSku = dialog.Value("sku").Split(' ')[0];
            EquipmentItem? selectedPart = CheckFixStore.FindPart(selectedSku);
            decimal retailPrice = selectedPart?.RetailPrice ?? 0m;
            decimal markup = Math.Max(0m, ShopStore.DefaultMarkupRate);
            decimal estimatedUnitCost = markup == 0m ? retailPrice : retailPrice / (1m + markup);
            int quantity = int.TryParse(dialog.Value("qty"), out int parsed) ? parsed : 0;
            if (dialog.Inputs["retailPrice"] is NumericUpDown retailInput)
                retailInput.Value = Math.Clamp(retailPrice, retailInput.Minimum, retailInput.Maximum);
            if (updateBatchTotal && !supplierTotalWasEdited && dialog.Inputs["batchCost"] is NumericUpDown batchInput)
            {
                updatingEstimate = true;
                batchInput.Value = Math.Clamp(decimal.Round(estimatedUnitCost * quantity, 2, MidpointRounding.AwayFromZero),
                    batchInput.Minimum, batchInput.Maximum);
                updatingEstimate = false;
            }
            decimal total = decimal.TryParse(dialog.Value("batchCost"), System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture, out decimal parsedCost) ? parsedCost : 0m;
            if (dialog.Inputs["unitCost"] is NumericUpDown calculated)
                calculated.Value = Math.Clamp(quantity > 0 ? decimal.Round(total / quantity, 2, MidpointRounding.AwayFromZero) : 0m,
                    calculated.Minimum, calculated.Maximum);
        }
        if (dialog.Inputs["batchCost"] is NumericUpDown batchCostInput)
            batchCostInput.ValueChanged += (_, _) => { if (!updatingEstimate) supplierTotalWasEdited = true; };
        dialog.ValuesChanged += () => UpdateEstimate(updateBatchTotal: true);
        UpdateEstimate(updateBatchTotal: true);
        if (dialog.ShowDialog(this) != DialogResult.OK) { entryValues.Clear(); return; }
        entryValues = fields.ToDictionary(field => field.Key, field => dialog.Value(field.Key), StringComparer.OrdinalIgnoreCase);
        string sku = EntryValue("sku").Split(' ')[0];
        EquipmentItem? part = CheckFixStore.FindPart(sku);
        string supplier = EntryValue("supplier");
        int qty = EntryInt("qty");
        decimal unitCost = EntryDecimal("unitCost");
        if (part == null || qty < 1 || unitCost < 0) return;
        part.Quantity += qty;
        part.Cost = unitCost;
        RecordStock(part, "Supplier Restock", qty, supplier.Split(' ')[0]);
        AllocateWaitingRepairParts();
=======
        if(!ShowEntry("Receive supplier restock",new EntryField("sku","Catalog part","choice",CheckFixStore.Parts.Select(p=>$"{p.AssetTag} — {p.Name}" ).ToArray()),new EntryField("supplier","Supplier","choice",ShopStore.Suppliers.Select(s=>$"{s.SupplierId} — {s.Name}").ToArray()),new EntryField("qty","Units received","number",Minimum:1,Maximum:100000,Initial:"1"),new EntryField("cost","Unit cost","decimal",Minimum:0,Maximum:100000000,Initial:"0")))return;
        string sku=EntryValue("sku").Split(' ')[0];var p=CheckFixStore.FindPart(sku)!;string supplier=EntryValue("supplier");int qty=EntryInt("qty");decimal unitCost=EntryDecimal("cost");if(qty<1||unitCost<0)return;p.Quantity+=qty;p.Cost=unitCost;RecordStock(p,"Supplier Restock",qty,supplier.Split(' ')[0]);AllocateWaitingRepairParts();
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    }
    private void ManageSupplierAction()
    {
        if(!ShowEntry("Add supplier",new EntryField("name","Supplier name","text"),new EntryField("email","Contact email","text"),new EntryField("phone","Phone","text")))return;string name=EntryValue("name");if(string.IsNullOrWhiteSpace(name))return;ShopStore.Suppliers.Add(new(ShopStore.NextId("SUP-",ShopStore.Suppliers.Select(s=>s.SupplierId)),name,EntryValue("email"),EntryValue("phone")));
    }

    private void ShowCustomerHistory()
    {
        var row=grids["Customers"].CurrentRow;if(row==null)return;
        string id=Convert.ToString(row.Cells[0].Value)??"";ShopCustomer? customer=ShopStore.Customer(id);if(customer==null)return;
        List<string[]> history=new();
        foreach(var device in ShopStore.Devices.Where(d=>d.CustomerId==id))history.Add(new[]{"Device",device.DeviceId,$"{device.DeviceType}: {device.Make} {device.Model}",device.SerialNumber,device.Specs});
        foreach(var sale in ShopStore.Sales.Where(s=>s.CustomerId==id).OrderByDescending(s=>s.SoldAt))
            foreach(var item in sale.Items)history.Add(new[]{"Sale",sale.SaleId,$"{item.Sku} SN {item.SerialNumber}",$"{item.LineTotal:C} / {sale.PaymentMethod}",$"{sale.SoldAt:g}; warranty {item.WarrantyExpires}"});
        foreach(var buyback in ShopStore.Buybacks.Where(b=>b.CustomerId==id).OrderByDescending(b=>b.BoughtAt))
            foreach(var item in buyback.Items)history.Add(new[]{"Buyback",buyback.BuybackId,$"{item.Name} SN {item.SerialNumber}",$"{item.Value:C} / {buyback.PayoutType}",$"{buyback.BoughtAt:g}; {item.Condition}; tested {item.Tested}"});
        foreach(var ticket in ShopStore.Repairs.Where(t=>t.CustomerId==id).OrderByDescending(t=>t.CreatedAt))history.Add(new[]{"Repair",ticket.TicketId,DeviceLabel(ticket.DeviceId),ticket.Status,$"{ticket.CreatedAt:g}; quote {ticket.ApprovedEstimate:C}; paid {ticket.AmountPaid:C}"});
        ShowHistoryDialog($"Customer history — {customer.Name} (store credit {customer.StoreCredit:C})",new[]{"TYPE","REFERENCE","ITEM / DEVICE","DETAIL","NOTES"},history);
    }

    private void ShowRestockHistory()
    {
        var rows=ShopStore.StockMovements.Where(m=>m.Type=="Supplier Restock").OrderByDescending(m=>m.RecordedAt).Select(m=>new[]{m.RecordedAt.ToString("g"),ShopStore.Suppliers.FirstOrDefault(s=>s.SupplierId==m.Reference)?.Name??m.Reference,m.Sku,CheckFixStore.FindPart(m.Sku)?.Name??"",m.Quantity.ToString(),m.UnitCost.ToString("C"),m.RecordedBy}).ToList();
        ShowHistoryDialog("Supplier restock history",new[]{"DATE","SUPPLIER","SKU","PART","UNITS","UNIT COST","RECORDED BY"},rows);
    }

    private void ShowHistoryDialog(string title,string[] headers,IEnumerable<string[]> records)
    {
        using Form dialog=new(){Text=title,StartPosition=FormStartPosition.CenterParent,Size=new Size(1050,560),MinimumSize=new Size(800,400),BackColor=Color.FromArgb(243,246,250)};
        var grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,SelectionMode=DataGridViewSelectionMode.FullRowSelect};
        foreach(string header in headers)grid.Columns.Add(header.Replace(" ",""),header);
        foreach(string[] record in records)grid.Rows.Add(record);
        dialog.Controls.Add(grid);NeumorphicTheme.Apply(dialog);dialog.ShowDialog(this);
    }
    private void EditShopPolicies()
    {
        if(!ShowEntry("Pricing and shop policies",new EntryField("markup","Default retail markup percent","decimal",Minimum:0,Maximum:1000,Initial:(ShopStore.DefaultMarkupRate*100m).ToString()),new EntryField("tax","Sales tax percent","decimal",Minimum:0,Maximum:100,Initial:(ShopStore.TaxRate*100m).ToString()),new EntryField("labor","Default repair labor rate per hour","decimal",Minimum:0,Maximum:10000000,Initial:ShopStore.DefaultLaborRate.ToString()),new EntryField("reorder","Default reorder alert quantity","number",Minimum:0,Maximum:100000,Initial:ShopStore.LowStockThreshold.ToString()),new EntryField("warranty","Service warranty months","number",Minimum:0,Maximum:60,Initial:ShopStore.ServiceWarrantyMonths.ToString())))return;
        decimal markup=EntryDecimal("markup"),tax=EntryDecimal("tax"),labor=EntryDecimal("labor");int reorder=EntryInt("reorder"),warranty=EntryInt("warranty");
        if(markup<0||tax<0||tax>100||labor<0||reorder<0||warranty<0||warranty>60){Warn("Enter non-negative values; tax cannot exceed 100% and service warranty is limited to 60 months.");return;}
        ShopStore.DefaultMarkupRate=markup/100m;ShopStore.TaxRate=tax/100m;ShopStore.DefaultLaborRate=labor;ShopStore.LowStockThreshold=reorder;ShopStore.ServiceWarrantyMonths=warranty;
        foreach(var p in CheckFixStore.Parts){p.RetailPrice=decimal.Round(p.Cost*(1+ShopStore.DefaultMarkupRate),2);p.ReorderThreshold=reorder;}
    }
    private void ExportReport()
    {
        using var dialog=new SaveFileDialog{Filter="CSV files|*.csv",FileName="checkfix-report.csv"};if(dialog.ShowDialog(this)!=DialogResult.OK)return;var lines=new List<string>{"Metric,Value,Details"};for(int i=0;i<grids["Reports"].Rows.Count;i++){var row=grids["Reports"].Rows[i];lines.Add(string.Join(",",row.Cells.Cast<DataGridViewCell>().Select(c=>"\""+Convert.ToString(c.Value)?.Replace("\"","\"\"")+"\"")));}File.WriteAllLines(dialog.FileName,lines); 
    }
    private RepairTicket? SelectedRepair(){var row=grids["Repairs"].CurrentRow;if(row==null)return null;return ShopStore.Repairs.FirstOrDefault(t=>t.TicketId==Convert.ToString(row.Cells[0].Value));}
    private void RecordStock(EquipmentItem p,string type,int qty,string refid)=>ShopStore.StockMovements.Add(new(ShopStore.NextId("SM-",ShopStore.StockMovements.Select(x=>x.MovementId)),p.AssetTag,type,qty,p.Cost,refid,user.DisplayName,DateTime.Now));
    private static int WarrantyMonths(string w)
    {
        if(DateTime.TryParse(w,out DateTime expiry))
        {
            if(expiry.Date<=DateTime.Today)return 0;
            return Math.Max(1,(expiry.Year-DateTime.Today.Year)*12+expiry.Month-DateTime.Today.Month-(expiry.Day<DateTime.Today.Day?1:0));
        }
        string normalized=w.Trim().ToLowerInvariant();
        int count=int.TryParse(new string(normalized.TakeWhile(char.IsDigit).ToArray()),out int value)?value:0;
        if(count==0)return 0;
        if(normalized.Contains("year")||normalized.EndsWith("y"))return count*12;
        if(normalized.Contains("month")||normalized.EndsWith("mo"))return count;
        return 0;
    }
    private void Warn(string message)=>MessageBox.Show(this,message,"CheckFix",MessageBoxButtons.OK,MessageBoxIcon.Warning);

    private string EntryValue(string key)
    {
        return entryValues.TryGetValue(key,out var value)?value:"";
    }
    private int EntryInt(string key)=>int.TryParse(EntryValue(key),out var n)?n:0;
    private decimal EntryDecimal(string key)=>decimal.TryParse(EntryValue(key),System.Globalization.NumberStyles.Number,System.Globalization.CultureInfo.InvariantCulture,out var n)?n:-1;
    private bool EntryBool(string key)=>bool.TryParse(EntryValue(key),out var b)&&b;

    private bool ShowEntry(string title,params EntryField[] fields)
    {
        foreach(var f in fields)if(f.Kind=="choice"&&(f.Options==null||f.Options.Length==0)){Warn($"No options are available for {f.Label}. Add the required record first.");return false;}
        using EntryDialogForm dialog=new();dialog.Configure(title,fields);
        if(dialog.ShowDialog(this)!=DialogResult.OK){entryValues.Clear();return false;}
        entryValues=fields.ToDictionary(field=>field.Key,field=>dialog.Value(field.Key),StringComparer.OrdinalIgnoreCase);
        return true;
    }
}
