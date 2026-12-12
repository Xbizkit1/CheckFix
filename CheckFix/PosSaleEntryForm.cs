namespace CheckFix;

/// <summary>Single-screen POS entry for customer, item, serials, discount, and payment.</summary>
public sealed class PosSaleEntryForm : EntryDialogForm
{
    private readonly Dictionary<string, EquipmentItem> parts;
    public string CustomerId => Value("customer").Split(' ')[0];
    public decimal Discount => decimal.TryParse(Value("discount"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal amount) ? amount : 0m;
    public string PaymentMethod => Value("method");
    public List<(EquipmentItem Part, int Quantity, string[] Serials)> Cart { get; } = new();

    public PosSaleEntryForm()
    {
        ShopStore.EnsureSeeded();
        parts = CheckFixStore.Parts.Where(IsSellable).ToDictionary(p => p.AssetTag, StringComparer.OrdinalIgnoreCase);
        string[] customers = ShopStore.Customers.Select(c => $"{c.CustomerId} — {c.Name}").ToArray();
        string[] products = parts.Values.Select(p => $"{p.AssetTag} — {p.Name} ({ShopStore.AvailableForSale(p)} available · {p.RetailPrice:C})").ToArray();
        if (products.Length == 0) products = new[] { "No sellable stock available" };
        Configure("Complete POS sale", new EntryField[]
        {
            new("customer", "Customer account — Select the buyer shown on the receipt and purchase history.", "choice", customers),
            new("sku", "PC part — Select the catalog product and review its available quantity and unit price.", "choice", products),
            new("quantity", "Units purchased — Enter how many units of this product are in this sale.", "number", Minimum: 1, Maximum: Math.Max(1, parts.Values.Select(ShopStore.AvailableForSale).DefaultIfEmpty(1).Max()), Initial: "1"),
            new("serials", "Unit serial numbers — Enter one unique serial number per unit, one per line; a saved serial fills a single-unit sale.", "multiline"),
            new("discount", "Sale discount — Enter the total discount in store currency; it cannot exceed the item subtotal.", "decimal", Minimum: 0, Maximum: 100000000, Initial: "0"),
            new("method", "Payment method — Choose how the customer pays for this transaction.", "choice", new[] { "Cash", "Card", "Digital Wallet", "Store Credit" })
        });
        if (Inputs["sku"] is ComboBox sku && Inputs["quantity"] is NumericUpDown quantity && Inputs["discount"] is NumericUpDown discount)
        {
            void UpdateLimits()
            {
                string key = Value("sku").Split(' ')[0];
                if (!parts.TryGetValue(key, out EquipmentItem? part)) return;
                quantity.Maximum = Math.Max(1, ShopStore.AvailableForSale(part));
                if (quantity.Value > quantity.Maximum) quantity.Value = quantity.Maximum;
                discount.Maximum = part.RetailPrice * quantity.Value;
                if (discount.Value > discount.Maximum) discount.Value = discount.Maximum;
            }
            sku.SelectedIndexChanged += (_, _) => UpdateLimits();
            quantity.ValueChanged += (_, _) => UpdateLimits();
            UpdateLimits();
        }
    }

    protected override bool ValidateEntry()
    {
        string key = Value("sku").Split(' ')[0];
        if (!parts.TryGetValue(key, out EquipmentItem? part) || !int.TryParse(Value("quantity"), out int quantity) || quantity < 1 || quantity > ShopStore.AvailableForSale(part))
        { MessageBox.Show(this, "Choose sellable stock and a quantity within the available count.", "POS sale", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        string[] supplied = Value("serials").Split(new[] { '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string[] saved = part.SerialNumber.Split(new[] { '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string[] serials = quantity == 1 ? new[] { supplied.FirstOrDefault() ?? saved.FirstOrDefault() ?? "" } : supplied;
        if (serials.Length != quantity || serials.Any(string.IsNullOrWhiteSpace) || serials.Distinct(StringComparer.OrdinalIgnoreCase).Count() != quantity)
        { MessageBox.Show(this, "Enter one unique serial number for every sold unit. A single-unit sale can use the catalog serial.", "Serial numbers", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        decimal subtotal = part.RetailPrice * quantity;
        if (Discount < 0 || Discount > subtotal)
        { MessageBox.Show(this, "Discount cannot exceed the item subtotal.", "POS discount", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        decimal total = subtotal - Discount + decimal.Round((subtotal - Discount) * ShopStore.TaxRate, 2);
        ShopCustomer? customer = ShopStore.Customer(CustomerId);
        if (customer == null || (PaymentMethod == "Store Credit" && customer.StoreCredit < total))
        { MessageBox.Show(this, "Choose a valid customer with enough store credit, or select another payment method.", "POS payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
        Cart.Clear(); Cart.Add((part, quantity, serials));
        return true;
    }

    private static bool IsSellable(EquipmentItem part) => ShopStore.AvailableForSale(part) > 0 && part.Condition != "For Parts/Defective" && part.Status is not ("Retired" or "Defective" or "Lost" or "Under Maintenance");
}
