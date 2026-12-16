using System.Drawing;
using CheckFix.Services;

namespace CheckFix;

/// <summary>Multi-item POS cart with stock, serial, discount, and payment validation.</summary>
public sealed class PosSaleEntryForm : Form
{
    private readonly Dictionary<string, EquipmentItem> parts;
    private readonly InventoryManager inventoryManager = new();
    private readonly SalesManager salesManager = new();
    private readonly ComboBox customerBox = new();
    private readonly ComboBox productBox = new();
    private readonly NumericUpDown quantityBox = new();
    private readonly TextBox serialBox = new();
    private readonly NumericUpDown discountBox = new();
    private readonly ComboBox paymentBox = new();
    private readonly DataGridView cartGrid = new();
    private readonly Label totalLabel = new();
    private readonly List<CartLine> cart = new();

    public string CustomerId => (customerBox.SelectedItem as ChoiceItem)?.Key ?? "";
    public decimal Discount => CalculateDiscount(Subtotal);
    public string PaymentMethod => paymentBox.SelectedItem?.ToString() ?? "";
    public List<(EquipmentItem Part, int Quantity, string[] Serials)> Cart { get; } = new();

    public PosSaleEntryForm()
    {
        ShopStore.EnsureSeeded();
        parts = CheckFixStore.Parts.Where(IsSellable).ToDictionary(p => p.AssetTag, StringComparer.OrdinalIgnoreCase);
        InitializeLayout();
    }

    private void InitializeLayout()
    {
        Text = "CheckFix POS checkout";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1000, 680);
        ClientSize = new Size(1080, 790);
        BackColor = Color.FromArgb(243, 246, 250);
        Font = new Font("Segoe UI", 9F);

        Label heading = new() { Text = "Complete POS sale", Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 45, 67), Location = new Point(24, 18), AutoSize = true };
        Controls.Add(heading);
        AddLabel("Customer", 26, 68);
        customerBox.DropDownStyle = ComboBoxStyle.DropDownList;
        customerBox.Location = new Point(145, 64); customerBox.Size = new Size(450, 30);
        foreach (ShopCustomer customer in ShopStore.Customers)
            customerBox.Items.Add(new ChoiceItem(customer.CustomerId, $"{customer.CustomerId} — {customer.Name}"));
        customerBox.DisplayMember = nameof(ChoiceItem.Label);
        if (customerBox.Items.Count > 0) customerBox.SelectedIndex = 0;
        Controls.Add(customerBox);

        AddLabel("Product", 26, 116);
        productBox.DropDownStyle = ComboBoxStyle.DropDownList;
        productBox.Location = new Point(145, 112); productBox.Size = new Size(510, 30);
        productBox.DisplayMember = nameof(ChoiceItem.Label); Controls.Add(productBox);
        AddLabel("Quantity", 678, 116);
        quantityBox.Minimum = 1; quantityBox.Maximum = 1; quantityBox.Value = 1;
        quantityBox.Location = new Point(747, 112); quantityBox.Size = new Size(92, 30); quantityBox.ThousandsSeparator = true;
        Controls.Add(quantityBox);

        AddLabel("Serial numbers (one per unit)", 26, 158);
        serialBox.Location = new Point(26, 182); serialBox.Size = new Size(720, 52); serialBox.Multiline = true;
        serialBox.ScrollBars = ScrollBars.Vertical; serialBox.PlaceholderText = "Optional for a single unit if its serial is already saved in the catalog";
        Controls.Add(serialBox);
        Button addButton = new NeumorphicButton { Text = "Add to cart", Location = new Point(770, 188), Size = new Size(140, 42) };
        addButton.Click += (_, _) => AddCartLine(); Controls.Add(addButton);

        cartGrid.Location = new Point(24, 256); cartGrid.Size = new Size(1016, 374);
        cartGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cartGrid.ReadOnly = true; cartGrid.AllowUserToAddRows = false; cartGrid.AllowUserToDeleteRows = false;
        cartGrid.RowHeadersVisible = false; cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cartGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; cartGrid.BackgroundColor = Color.White;
        cartGrid.Columns.Add("Sku", "SKU"); cartGrid.Columns.Add("Product", "PRODUCT"); cartGrid.Columns.Add("Quantity", "QTY");
        cartGrid.Columns.Add("Serials", "SERIAL NUMBERS"); cartGrid.Columns.Add("UnitPrice", "UNIT PRICE"); cartGrid.Columns.Add("LineTotal", "LINE TOTAL");
        Controls.Add(cartGrid);
        Button removeButton = new NeumorphicButton { Text = "Remove selected item", Location = new Point(24, 638), Size = new Size(190, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        removeButton.Click += (_, _) => RemoveSelectedLine(); Controls.Add(removeButton);

        AddLabel("Discount (15% at ₱8,000)", 24, 688);
        discountBox.DecimalPlaces = 2; discountBox.Maximum = 100000000m; discountBox.ThousandsSeparator = true;
        discountBox.ReadOnly = true;
        discountBox.Location = new Point(215, 684); discountBox.Size = new Size(90, 30); discountBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        discountBox.ValueChanged += (_, _) => RefreshTotals(); Controls.Add(discountBox);
        AddLabel("Payment", 320, 688);
        paymentBox.DropDownStyle = ComboBoxStyle.DropDownList;
        paymentBox.Items.AddRange(new object[] { "Cash", "Card", "Digital Wallet", "Store Credit" }); paymentBox.SelectedIndex = 0;
        paymentBox.Location = new Point(382, 684); paymentBox.Size = new Size(150, 30); paymentBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(paymentBox);
        totalLabel.Text = "Subtotal: ₱0.00   Tax: ₱0.00   Total: ₱0.00";
        totalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold); totalLabel.Location = new Point(555, 687); totalLabel.AutoSize = true;
        totalLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(totalLabel);

        Button cancelButton = new NeumorphicButton { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(110, 38), Location = new Point(788, 738), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        Button checkoutButton = new NeumorphicButton { Text = "Complete sale", Size = new Size(140, 38), Location = new Point(900, 738), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
        checkoutButton.Click += (_, _) => CompleteCheckout();
        Controls.Add(cancelButton); Controls.Add(checkoutButton);
        AcceptButton = checkoutButton; CancelButton = cancelButton;
        productBox.SelectedIndexChanged += (_, _) => UpdateQuantityLimit();
        RefreshProductOptions(); RefreshTotals(); NeumorphicTheme.Apply(this);
    }

    private void AddLabel(string text, int x, int y) => Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(56, 72, 92) });

    private EquipmentItem? SelectedPart => productBox.SelectedItem is ChoiceItem choice && parts.TryGetValue(choice.Key, out EquipmentItem? part) ? part : null;

    private void RefreshProductOptions()
    {
        string? previous = (productBox.SelectedItem as ChoiceItem)?.Key;
        IReadOnlyList<EquipmentItem> matches = parts.Values
            .Where(part => salesManager.AvailableToSell(part) > 0)
            .OrderBy(part => part.Name, StringComparer.OrdinalIgnoreCase).ToArray();
        productBox.BeginUpdate(); productBox.Items.Clear();
        foreach (EquipmentItem part in matches)
            productBox.Items.Add(new ChoiceItem(part.AssetTag,
                $"{part.Name} ({part.AssetTag}) — {salesManager.AvailableToSell(part)} available at {part.RetailPrice:C2}"));
        int index = -1;
        for (int i = 0; i < productBox.Items.Count; i++)
            if (string.Equals(((ChoiceItem)productBox.Items[i]).Key, previous, StringComparison.OrdinalIgnoreCase)) index = i;
        if (productBox.Items.Count > 0) productBox.SelectedIndex = index >= 0 ? index : 0;
        productBox.EndUpdate(); UpdateQuantityLimit();
    }

    private int CartQuantity(string sku) => cart.Where(line => line.Part.AssetTag.Equals(sku, StringComparison.OrdinalIgnoreCase)).Sum(line => line.Quantity);

    private void UpdateQuantityLimit()
    {
        EquipmentItem? part = SelectedPart;
        int available = part == null ? 0 : salesManager.AvailableToSell(part) - CartQuantity(part.AssetTag);
        quantityBox.Maximum = Math.Max(1, available);
        if (quantityBox.Value > quantityBox.Maximum) quantityBox.Value = quantityBox.Maximum;
        quantityBox.Enabled = available > 0;
    }

    private void AddCartLine()
    {
        EquipmentItem? part = SelectedPart;
        if (part == null) { Warn("There are no sellable parts in stock."); return; }
        int quantity = decimal.ToInt32(quantityBox.Value);
        int available = salesManager.AvailableToSell(part) - CartQuantity(part.AssetTag);
        if (!salesManager.CanSell(part, quantity) || quantity > available) { Warn("The requested quantity exceeds available stock after repair reservations and items already in this cart, or the part is not sellable."); return; }

        string[] supplied = ParseSerials(serialBox.Text);
        HashSet<string> usedSerials = new(cart.SelectMany(line => line.Serials), StringComparer.OrdinalIgnoreCase);
        string[] saved = ParseSerials(part.SerialNumber).Where(serial => !usedSerials.Contains(serial)).ToArray();
        string[] serials = supplied.Length == 0 && saved.Length >= quantity ? saved.Take(quantity).ToArray() : supplied;
        if (serials.Length != quantity || serials.Any(string.IsNullOrWhiteSpace) || serials.Distinct(StringComparer.OrdinalIgnoreCase).Count() != quantity || serials.Any(usedSerials.Contains))
        { Warn($"Enter {quantity} unique serial number(s) for {part.Name}. Saved catalog serials are used automatically when available."); return; }

        cart.Add(new CartLine(part, quantity, serials));
        RefreshCart(); serialBox.Clear(); UpdateQuantityLimit();
    }

    private void RemoveSelectedLine()
    {
        if (cartGrid.CurrentRow == null) return;
        int index = cartGrid.CurrentRow.Index;
        if (index < 0 || index >= cart.Count) return;
        cart.RemoveAt(index); RefreshCart(); UpdateQuantityLimit();
    }

    private void RefreshCart()
    {
        cartGrid.Rows.Clear();
        foreach (CartLine line in cart)
            cartGrid.Rows.Add(line.Part.AssetTag, line.Part.Name, line.Quantity, string.Join(", ", line.Serials), line.Part.RetailPrice.ToString("C2"), (line.Part.RetailPrice * line.Quantity).ToString("C2"));
        decimal subtotal = Subtotal;
        discountBox.Maximum = Math.Max(0m, Math.Min(100000000m, subtotal));
        if (discountBox.Value > discountBox.Maximum) discountBox.Value = discountBox.Maximum;
        RefreshTotals();
    }

    private decimal Subtotal => cart.Sum(line => line.Part.RetailPrice * line.Quantity);

    private void RefreshTotals()
    {
        decimal subtotal = Subtotal;
        decimal discount = CalculateDiscount(subtotal);
        if (discountBox.Value != discount) discountBox.Value = discount;
        decimal taxable = Math.Max(0, subtotal - discount);
        decimal tax = salesManager.TaxFor(subtotal, discount);
        totalLabel.Text = $"Subtotal: {subtotal:C2}   Tax: {tax:C2}   Total: {taxable + tax:C2}";
    }

    private decimal CalculateDiscount(decimal subtotal) => salesManager.DiscountFor(subtotal);

    private void CompleteCheckout()
    {
        if (customerBox.SelectedItem is not ChoiceItem customer) { Warn("Register or select a customer before checkout."); return; }
        if (cart.Count == 0) { Warn("Add at least one product to the cart."); return; }
        decimal discount = CalculateDiscount(Subtotal);
        decimal taxable = Math.Max(0, Subtotal - discount);
        decimal total = taxable + salesManager.TaxFor(Subtotal, discount);
        ShopCustomer? buyer = ShopStore.Customer(customer.Key);
        if (buyer == null || (PaymentMethod == "Store Credit" && buyer.StoreCredit < total)) { Warn("The selected customer does not have enough store credit. Choose another payment method or reduce the discount."); return; }
        foreach (var skuLines in cart.GroupBy(line => line.Part.AssetTag, StringComparer.OrdinalIgnoreCase))
            if (skuLines.Sum(line => line.Quantity) > salesManager.AvailableToSell(skuLines.First().Part)) { Warn($"Available stock changed for {skuLines.First().Part.Name}. Remove or reduce that line before checkout."); return; }

        Cart.Clear(); Cart.AddRange(cart.Select(line => (line.Part, line.Quantity, line.Serials.ToArray())));
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Warn(string message) => MessageBox.Show(this, message, "POS checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static string[] ParseSerials(string value) => value.Split(new[] { '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private bool IsSellable(EquipmentItem part) => salesManager.CanSell(part, 1);

    private sealed record CartLine(EquipmentItem Part, int Quantity, string[] Serials);
    private sealed record ChoiceItem(string Key, string Label) { public override string ToString() => Label; }
}
