using System.Drawing;
using CheckFix.Services;

namespace CheckFix;

/// <summary>Creates supplier purchase orders and receives all or part of an order into stock.</summary>
public sealed class SupplierPurchaseForm : Form
{
    private readonly UserAccount user;
    private readonly InventoryManager inventoryManager = new();
    private readonly DataGridView grid = new();

    public SupplierPurchaseForm(UserAccount account)
    {
        user = account;
        Text = "Supplier purchase orders | CheckFix";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(900, 520);
        ClientSize = new Size(1050, 590);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 9F);

        Label title = new() { Text = "Supplier purchase orders", Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = Color.FromArgb(29, 45, 67), Location = new Point(22, 18), AutoSize = true };
        Label description = new() { Text = "Create orders, receive partial deliveries, and keep the supplier cost and stock ledger together.",
            ForeColor = Color.FromArgb(105, 121, 142), Location = new Point(24, 55), AutoSize = true };
        grid.Location = new Point(22, 106); grid.Size = new Size(1004, 400);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor = Color.White;
        grid.Columns.Add("Order", "ORDER"); grid.Columns.Add("Supplier", "SUPPLIER"); grid.Columns.Add("Ordered", "ORDERED");
        grid.Columns.Add("Expected", "EXPECTED"); grid.Columns.Add("Items", "ITEMS"); grid.Columns.Add("OrderedUnits", "UNITS ORDERED");
        grid.Columns.Add("ReceivedUnits", "UNITS RECEIVED"); grid.Columns.Add("Cost", "ORDER VALUE"); grid.Columns.Add("Status", "STATUS");

        Button create = new NeumorphicButton { Text = "Create purchase order", Location = new Point(22, 76), Size = new Size(205, 38) };
        create.Click += (_, _) => CreateOrder();
        Button receive = new NeumorphicButton { Text = "Receive selected order", Location = new Point(240, 76), Size = new Size(215, 38) };
        receive.Click += (_, _) => ReceiveOrder();
        Button close = new NeumorphicButton { Text = "Close", Location = new Point(916, 526), Size = new Size(110, 38), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        close.Click += (_, _) => Close();
        Controls.AddRange(new Control[] { title, description, create, receive, grid, close });
        RefreshOrders(); NeumorphicTheme.Apply(this);
    }

    private void CreateOrder()
    {
        if (ShopStore.Suppliers.Count == 0) { MessageBox.Show(this, "Add a supplier before creating an order.", "Supplier required", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (CheckFixStore.Parts.Count == 0) { MessageBox.Show(this, "Add a catalog part before creating an order.", "Catalog required", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!EntryDialogForm.TryShow(this, "Create supplier purchase order", out Dictionary<string, string> values,
            new EntryField("supplier", "Supplier", "choice", ShopStore.Suppliers.Select(supplier => $"{supplier.SupplierId} — {supplier.Name}").ToArray()),
            new EntryField("expected", "Expected delivery date", "date", Initial: DateTime.Today.AddDays(7).ToString("yyyy-MM-dd")),
            new EntryField("lines", "Order lines — Enter one per line as SKU, quantity, unit cost; for example CPU-1002,4,9500.00.", "multiline"))) return;

        string supplierId = values["supplier"].Split(' ')[0];
        if (!ShopStore.Suppliers.Any(supplier => supplier.SupplierId == supplierId))
        { MessageBox.Show(this, "Select a valid supplier.", "Invalid supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        List<(EquipmentItem Part, int Quantity, decimal Cost)> orderLines = new();
        HashSet<string> skus = new(StringComparer.OrdinalIgnoreCase);
        foreach (string text in values["lines"].Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] columns = text.Split(',', 3, StringSplitOptions.TrimEntries);
            if (columns.Length != 3 || CheckFixStore.FindPart(columns[0]) is not { } part
                || part.Status is "Retired" or "Lost" || !int.TryParse(columns[1], out int quantity) || quantity < 1
                || !decimal.TryParse(columns[2], System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal unitCost)
                || unitCost < 0 || !skus.Add(part.AssetTag))
            {
                MessageBox.Show(this, $"Invalid or repeated order line: {text}\nUse a valid SKU, positive whole quantity, and non-negative unit cost.",
                    "Check order lines", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            orderLines.Add((part, quantity, unitCost));
        }
        if (orderLines.Count == 0) { MessageBox.Show(this, "Enter at least one order line.", "Order is empty", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        string orderId = ShopStore.NextId("PO-", ShopStore.PurchaseOrders.Select(order => order.OrderId));
        DateTime expectedAt = DateTime.TryParse(values["expected"], out DateTime expected) ? expected.Date : DateTime.Today.AddDays(7);
        PurchaseOrder order = new(orderId, supplierId, user.DisplayName, DateTime.Now, expectedAt);
        foreach (var line in orderLines)
            order.Lines.Add(new PurchaseOrderLine(ShopStore.NextId("POL-", ShopStore.PurchaseOrders.SelectMany(existing => existing.Lines).Select(existing => existing.LineId)),
                orderId, line.Part.AssetTag, line.Quantity, line.Cost));
        ShopStore.PurchaseOrders.Add(order);
        RefreshOrders();
    }

    private void ReceiveOrder()
    {
        PurchaseOrder? order = SelectedOrder();
        if (order == null) { MessageBox.Show(this, "Select a purchase order first.", "No order selected", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        PurchaseOrderLine[] remaining = order.Lines.Where(line => line.QuantityRemaining > 0).ToArray();
        if (remaining.Length == 0) { MessageBox.Show(this, "This order has already been fully received.", "Order complete", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        if (!EntryDialogForm.TryShow(this, $"Receive delivery for {order.OrderId}", out Dictionary<string, string> values,
            new EntryField("line", "Order item", "choice", remaining.Select(line =>
            {
                EquipmentItem? part = CheckFixStore.FindPart(line.Sku);
                return $"{line.LineId} — {line.Sku} {part?.Name ?? "(missing catalog part)"}, {line.QuantityRemaining} remaining";
            }).ToArray()),
            new EntryField("qty", "Units received — Cannot exceed the unreceived quantity on this order.", "number", Minimum: 1,
                Maximum: remaining.Max(line => line.QuantityRemaining), Initial: "1"),
            new EntryField("total", "Actual total cost for this delivery — Enter the supplier invoice total for the selected quantity.", "decimal", Minimum: 0, Maximum: 100000000, Initial: "0"))) return;

        string lineId = values["line"].Split(' ')[0];
        PurchaseOrderLine? orderLine = order.Lines.FirstOrDefault(line => line.LineId == lineId);
        if (orderLine == null || !int.TryParse(values["qty"], out int quantity) || quantity < 1 || quantity > orderLine.QuantityRemaining
            || !decimal.TryParse(values["total"], System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal totalCost)
            || totalCost < 0)
        { MessageBox.Show(this, "The received quantity or invoice total is invalid.", "Check delivery", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        EquipmentItem? part = CheckFixStore.FindPart(orderLine.Sku);
        if (part == null || part.Status is "Retired" or "Lost")
        { MessageBox.Show(this, "The catalog part is missing, retired, or lost. Correct the catalog before receiving this delivery.", "Part unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        decimal deliveredUnitCost = decimal.Round(totalCost / quantity, 2, MidpointRounding.AwayFromZero);
        int oldQuantity = part.Quantity;
        decimal weightedCost = oldQuantity + quantity == 0 ? deliveredUnitCost
            : decimal.Round((part.Cost * oldQuantity + totalCost) / (oldQuantity + quantity), 2, MidpointRounding.AwayFromZero);
        part.Quantity += quantity;
        part.Cost = weightedCost;
        part.RetailPrice = decimal.Round(weightedCost * (1m + ShopStore.DefaultMarkupRate), 2, MidpointRounding.AwayFromZero);
        orderLine.QuantityReceived += quantity;
        orderLine.UnitCost = deliveredUnitCost;
        order.Status = order.Lines.All(line => line.QuantityRemaining == 0) ? "Received" : "Partially Received";
        inventoryManager.RecordStockMovement(part, "Supplier Restock", quantity, deliveredUnitCost, order.SupplierId, user.DisplayName);
        RefreshOrders();
    }

    private PurchaseOrder? SelectedOrder()
    {
        if (grid.CurrentRow == null) return null;
        string id = Convert.ToString(grid.CurrentRow.Cells[0].Value) ?? "";
        return ShopStore.PurchaseOrders.FirstOrDefault(order => order.OrderId == id);
    }

    private void RefreshOrders()
    {
        grid.Rows.Clear();
        foreach (PurchaseOrder order in ShopStore.PurchaseOrders.OrderByDescending(order => order.OrderedAt))
        {
            int ordered = order.Lines.Sum(line => line.Quantity);
            int received = order.Lines.Sum(line => line.QuantityReceived);
            grid.Rows.Add(order.OrderId, ShopStore.Suppliers.FirstOrDefault(supplier => supplier.SupplierId == order.SupplierId)?.Name ?? order.SupplierId,
                order.OrderedAt.ToString("g"), order.ExpectedAt.ToString("d"), order.Lines.Count, ordered, received,
                order.OrderedTotal.ToString("C2"), order.Status);
        }
    }
}
