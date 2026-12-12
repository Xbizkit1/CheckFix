namespace CheckFix;

/// <summary>Reservation details rendered in the shared entry form.</summary>
public class ReservationRequestForm : EntryDialogForm
{
    public string AssetTag => Value("part").Split(' ')[0];
    public string PartName => CheckFixStore.FindPart(AssetTag)?.Name ?? "";
    public int Quantity => int.TryParse(Value("quantity"), out int quantity) ? quantity : 0;
    public string BorrowerId => Value("borrower").Split(' ')[0];
    public string Borrower => CheckFixStore.FindBorrower(BorrowerId)?.FullName ?? "";
    public DateTime PickupDate => DateTime.TryParse(Value("pickup"), out DateTime date) ? date.Date : DateTime.Today;
    public DateTime ReturnDate => DateTime.TryParse(Value("return"), out DateTime date) ? date.Date : DateTime.Today;

    public ReservationRequestForm()
    {
        CheckFixStore.EnsureSeeded();
        DateTime pickup = DateTime.Today, due = DateTime.Today.AddDays(Math.Max(1, Math.Min(2, CheckFixStore.MaximumCheckoutDays)));
        string[] parts = CheckFixStore.Parts.Where(p => p.Status is not ("Retired" or "Lost" or "Under Maintenance")).Select(p => $"{p.AssetTag} — {p.Name}").ToArray();
        string[] borrowers = CheckFixStore.Borrowers.Select(b => $"{b.BorrowerId} — {b.FullName}").ToArray();
        Configure("Create reservation request", new EntryField[]
        {
            new("part", "PC part requested — Select the catalog item the borrower needs.", "choice", parts.Length == 0 ? new[] { "No parts available" } : parts),
            new("quantity", "Number of units — Quantity requested for the reservation.", "number", Minimum: 1, Maximum: 100000, Initial: "1"),
            new("borrower", "Borrower making the request — Select the person responsible for the reserved part.", "choice", borrowers.Length == 0 ? new[] { "No borrowers registered" } : borrowers),
            new("pickup", "Requested pickup date — Earliest date the borrower plans to collect the part.", "date", Initial: pickup.ToString("yyyy-MM-dd")),
            new("return", "Requested return date — Date the borrower plans to return the part.", "date", Initial: due.ToString("yyyy-MM-dd"))
        });
    }

    protected override bool ValidateEntry()
    {
        EquipmentItem? part = CheckFixStore.FindPart(AssetTag);
        Borrower? borrower = CheckFixStore.FindBorrower(BorrowerId);
        if (part == null || borrower == null || Quantity < 1 || !borrower.CanBorrow)
        {
            MessageBox.Show(this, "Choose an available PC part and an eligible borrower.", "Reservation details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (PickupDate < DateTime.Today || ReturnDate <= PickupDate || ReturnDate > DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays))
        {
            MessageBox.Show(this, "Pickup must be today or later, return must follow pickup, and the dates must fit the checkout policy.", "Reservation dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        int pending = CheckFixStore.Reservations.Where(r => r.BorrowerId == BorrowerId && (r.Status is "Requested" or "Approved")).Sum(r => r.Quantity);
        if (borrower.ActiveCheckoutCount + pending + Quantity > borrower.BorrowingLimit)
        {
            MessageBox.Show(this, "The borrower would exceed their checkout limit.", "Reservation limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        int occupied = CheckFixStore.Reservations.Where(r => r.AssetTag == part.AssetTag && (r.Status is "Requested" or "Approved") && PickupDate <= r.ReturnDate && r.PickupDate <= ReturnDate).Sum(r => r.Quantity);
        occupied += CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out" && PickupDate <= c.DueDate && c.CheckoutDate <= ReturnDate).Sum(c => c.Quantity);
        if (part.Status == "Under Maintenance" || occupied + Quantity > part.Quantity)
        {
            MessageBox.Show(this, "The selected quantity is unavailable for the requested date range.", "Availability conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
}
