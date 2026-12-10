#nullable disable
namespace CheckFix;

public partial class ReservationRequestForm : Form
{
    public string AssetTag => (partComboBox.SelectedItem as EquipmentItem)?.AssetTag ?? "";
    public string PartName => (partComboBox.SelectedItem as EquipmentItem)?.Name ?? "";
    public int Quantity => Decimal.ToInt32(quantityControl.Value);
    public string BorrowerId => (borrowerComboBox.SelectedItem as Borrower)?.BorrowerId ?? "";
    public string Borrower => (borrowerComboBox.SelectedItem as Borrower)?.FullName ?? "";
    public DateTime PickupDate => pickupPicker.Value.Date;
    public DateTime ReturnDate => returnPicker.Value.Date;

    public ReservationRequestForm()
    {
        InitializeComponent();
        NeumorphicTheme.Apply(this);
        if (DesignTime.IsActive) return;
        CheckFixStore.EnsureSeeded();
        categoryFilter.Items.Add("All categories"); categoryFilter.Items.AddRange(CheckFixStore.Categories.Cast<object>().ToArray()); categoryFilter.SelectedIndex = 0;
        locationFilter.Items.Add("All locations"); locationFilter.Items.AddRange(CheckFixStore.Locations.Cast<object>().ToArray()); locationFilter.SelectedIndex = 0;
        borrowerComboBox.DataSource = CheckFixStore.Borrowers.ToList();
        borrowerComboBox.DisplayMember = nameof(CheckFix.Borrower.FullName);
        borrowerComboBox.ValueMember = nameof(CheckFix.Borrower.BorrowerId);
        categoryFilter.SelectedIndexChanged += (s,e) => RefreshParts();
        locationFilter.SelectedIndexChanged += (s,e) => RefreshParts();
        pickupPicker.ValueChanged += (s,e) => RefreshParts();
        returnPicker.ValueChanged += (s,e) => RefreshParts();
        partComboBox.SelectedIndexChanged += (s,e) => UpdateQuantityLimit();
        RefreshParts();
        UpdateQuantityLimit();
    }

    private void RefreshParts()
    {
        if (partComboBox == null) return;
        string category = Convert.ToString(categoryFilter.SelectedItem) ?? "All categories";
        string location = Convert.ToString(locationFilter.SelectedItem) ?? "All locations";
        var parts = CheckFixStore.Parts.Where(p =>
            (category == "All categories" || p.Category == category) &&
            (location == "All locations" || p.Location == location) &&
            p.Status != "Retired" && p.Status != "Lost" &&
            HasDateAvailability(p, pickupPicker.Value.Date, returnPicker.Value.Date)).ToList();
        partComboBox.DataSource = null;
        partComboBox.DataSource = parts;
        partComboBox.DisplayMember = nameof(EquipmentItem.Name);
        partComboBox.ValueMember = nameof(EquipmentItem.AssetTag);
        UpdateQuantityLimit();
    }

    private void UpdateQuantityLimit()
    {
        if (quantityControl == null) return;
        int maximum = Math.Max(1, (partComboBox.SelectedItem as EquipmentItem)?.Quantity ?? 1);
        quantityControl.Maximum = maximum;
        if (quantityControl.Value > maximum) quantityControl.Value = maximum;
    }

    private static bool HasDateAvailability(EquipmentItem part, DateTime pickup, DateTime due)
    {
        if (part.Status == "Under Maintenance") return false;
        int occupied = CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag &&
            (r.Status == "Requested" || r.Status == "Approved") && pickup <= r.ReturnDate && r.PickupDate <= due).Sum(r => r.Quantity);
        occupied += CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out" &&
            pickup <= c.DueDate && c.CheckoutDate <= due).Sum(c => c.Quantity);
        return part.Quantity > 0 && occupied < part.Quantity;
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BorrowerId) || string.IsNullOrWhiteSpace(AssetTag) || Quantity < 1)
        {
            MessageBox.Show(this, "Choose an available part and borrower.", "Missing reservation details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        Borrower borrower = CheckFixStore.FindBorrower(BorrowerId);
        int pendingReservations = CheckFixStore.Reservations.Where(r => r.BorrowerId == BorrowerId && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
        if (borrower == null || !borrower.CanBorrow || borrower.ActiveCheckoutCount + pendingReservations + Quantity > borrower.BorrowingLimit)
        {
            MessageBox.Show(this, "This borrower is suspended, at their checkout limit, or has an unresolved damage hold.", "Borrower not eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        if (PickupDate < DateTime.Today || ReturnDate <= PickupDate)
        {
            MessageBox.Show(this, "Pickup must be today or later, and return must be after pickup.", "Invalid date range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        if (ReturnDate > DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays))
        {
            MessageBox.Show(this, "The requested period exceeds the current checkout policy.", "Checkout policy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}

