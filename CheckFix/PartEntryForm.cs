using System.Windows.Forms;

namespace CheckFix;

/// <summary>Catalog data entry rendered by the shared CheckFix entry form.</summary>
public class PartEntryForm : EntryDialogForm
{
    private bool updatingSuggestedPrice;
    private bool retailPriceEdited;

    public string AssetTag => Value("sku");
    public string AssetName => Value("name");
    public string Description => Value("description");
    public string AssetCategory => Value("category");
    public string AssetLocation => Value("location");
    public string AssetBrand => Value("brand");
    public string AssetModel => Value("model");
    public string SerialNumber => Value("serials");
    public DateTime PurchaseDate => DateTime.TryParse(Value("purchase"), out DateTime date) ? date.Date : DateTime.Today;
    public decimal Cost => decimal.TryParse(Value("cost"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal cost) ? cost : 0m;
    public decimal RetailPrice => decimal.TryParse(Value("retail"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal price) ? price : 0m;
    public string WarrantyExpiry => Value("warranty");
    public string ItemCondition => Value("condition");
    public string ItemStatus => "In Stock";
    public int Quantity => int.TryParse(Value("quantity"), out int quantity) ? quantity : 0;
    public string PhotoPath => Value("photo");
    public string AcquisitionNote => Value("acquisition");
    public string KeySpecs => Value("specs");

    public PartEntryForm() : this(null, "") { }

    public PartEntryForm(DataGridViewRow? row, string existingPhotoPath = "")
    {
        CheckFixStore.EnsureSeeded();
        bool editing = row != null;
        Configure(editing ? "Edit PC component" : "Add PC component", new EntryField[]
        {
            new("sku", "Part SKU — Unique stock code used to identify this exact catalog item.", "text", Initial: Cell(row,0), ReadOnly: editing),
            new("name", "Part name — Manufacturer and product name shown to staff and customers.", "text", Initial: Cell(row,1)),
            new("description", "Product description — Main features, included items, or other useful identification details.", "multiline", Initial: Cell(row,2)),
            new("category", "Component category — Select an existing type or enter a new category.", "editable-choice", CheckFixStore.Categories.ToArray(), Initial: Cell(row,3)),
            new("brand", "Manufacturer or brand — Company that produced the component.", "text", Initial: Cell(row,4)),
            new("model", "Model or manufacturer part number — Exact product model for identification and compatibility.", "text", Initial: Cell(row,5)),
            new("serials", "Serial number(s) — Enter one identifier per physical unit, separated by a new line.", "multiline", Initial: Cell(row,6)),
            new("purchase", "Purchase date — Date the shop acquired this inventory.", "date", Initial: Cell(row,7,DateTime.Today.ToString("yyyy-MM-dd"))),
            new("cost", "Unit purchase cost — Amount the shop paid for one unit, before retail markup.", "decimal", Minimum: 0, Maximum: 100000000, Initial: Cell(row,8,"0")),
            new("retail", "Unit retail price — Amount charged to the customer for one unit; suggested from the default markup.", "decimal", Minimum: 0, Maximum: 100000000, Initial: Cell(row,17,"0")),
            new("warranty", "Manufacturer warranty — Expiry date, coverage duration, “Lifetime,” or “No warranty.”", "text", Initial: Cell(row,9)),
            new("location", "Storage location — Shelf, bin, counter, or repair area where staff can find the item.", "text", Initial: Cell(row,10)),
            new("condition", "Physical condition — Select the inspected sale condition of this stock.", "choice", new[] { "Brand New", "Open Box", "Refurbished", "Used/Tested", "For Parts/Defective" }, Initial: Cell(row,11,"Brand New")),
            new("quantity", "Units in stock — Number of individual units currently held by the shop.", "number", Minimum: 0, Maximum: 100000, Initial: Cell(row,13,"1"), ReadOnly: editing),
            new("photo", "Product photo — Optional image used to identify the component in the catalog.", "file", Initial: existingPhotoPath),
            new("acquisition", "Acquisition source — Supplier, purchase order, or other source for this stock.", "text", Initial: Cell(row,15), ReadOnly: editing),
            new("specs", "Key specifications — Socket, memory generation, capacity, wattage, dimensions, or compatibility details.", "multiline", Initial: Cell(row,16))
        });

        if (Inputs["cost"] is NumericUpDown costInput && Inputs["retail"] is NumericUpDown retailInput)
        {
            retailInput.ValueChanged += (_, _) => { if (!updatingSuggestedPrice) retailPriceEdited = true; };
            if (!editing)
            {
                costInput.ValueChanged += (_, _) =>
                {
                    if (retailPriceEdited) return;
                    updatingSuggestedPrice = true;
                    retailInput.Value = Math.Clamp(decimal.Round(costInput.Value * (1 + ShopStore.DefaultMarkupRate), 2), retailInput.Minimum, retailInput.Maximum);
                    updatingSuggestedPrice = false;
                };
            }
            else retailPriceEdited = true;
        }
    }

    public EquipmentItem ToEquipmentItem()
    {
        EquipmentItem part = new(AssetTag, AssetName, Description, AssetCategory, AssetBrand, AssetModel, SerialNumber, PurchaseDate, Cost, WarrantyExpiry, AssetLocation, ItemCondition, "In Stock", Quantity, PhotoPath)
        { RetailPrice = RetailPrice, ReorderThreshold = ShopStore.LowStockThreshold, KeySpecs = KeySpecs };
        return part;
    }

    protected override bool ValidateEntry()
    {
        if (new[] { AssetTag, AssetName, Description, AssetCategory, AssetBrand, AssetModel, SerialNumber, WarrantyExpiry, AssetLocation }.Any(string.IsNullOrWhiteSpace)
            || Quantity < 1 || PurchaseDate > DateTime.Today || (!string.IsNullOrWhiteSpace(PhotoPath) && !File.Exists(PhotoPath)))
        {
            MessageBox.Show(this, "Complete the part details. If you choose a photo, it must be an existing image. Purchase date cannot be in the future.", "Check part details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    private static string Cell(DataGridViewRow? row, int index, string fallback = "")
    {
        if (row == null || index >= row.Cells.Count) return fallback;
        string value = Convert.ToString(row.Cells[index].Value) ?? "";
        if (index == 8 && decimal.TryParse(value, System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out decimal cost)) return cost.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (index == 17 && decimal.TryParse(value, System.Globalization.NumberStyles.Currency, System.Globalization.CultureInfo.CurrentCulture, out decimal price)) return price.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (index == 7 && DateTime.TryParse(value, out DateTime date)) return date.ToString("yyyy-MM-dd");
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }
}
