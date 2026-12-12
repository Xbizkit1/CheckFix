namespace CheckFix;

/// <summary>Checkout details rendered in the shared entry form.</summary>
public class PartIssueForm : EntryDialogForm
{
    public string BorrowerId => Value("borrower").Split(' ')[0];
    public string BorrowerName => CheckFixStore.FindBorrower(BorrowerId)?.FullName ?? "";
    public DateTime DueDate => DateTime.TryParse(Value("due"), out DateTime due) ? due.Date : DateTime.Today;
    public string CheckoutCondition => Value("condition");

    public PartIssueForm() : this("", null) { }

    public PartIssueForm(string borrowerId, DateTime? dueDate = null)
    {
        CheckFixStore.EnsureSeeded();
        DateTime maxDate = DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays);
        DateTime initialDate = dueDate?.Date ?? DateTime.Today.AddDays(Math.Min(7, CheckFixStore.MaximumCheckoutDays));
        if (initialDate < DateTime.Today) initialDate = DateTime.Today;
        if (initialDate > maxDate) initialDate = maxDate;
        string[] borrowers = CheckFixStore.Borrowers.Where(b => b.CanBorrow).Select(b => $"{b.BorrowerId} — {b.FullName}").ToArray();
        Configure("Issue PC part", new EntryField[]
        {
            new("borrower", "Borrower receiving the part — Only active borrowers who meet policy are listed.", "choice", borrowers, Initial: borrowers.FirstOrDefault(option => option.StartsWith(borrowerId + " ", StringComparison.OrdinalIgnoreCase))),
            new("due", "Expected return date — Select when the borrower must return the issued part.", "date", Initial: initialDate.ToString("yyyy-MM-dd")),
            new("condition", "Condition at handoff — Record the part’s visible condition before it leaves inventory.", "choice", new[] { "New", "Good", "Fair", "Damaged / inspection required" }, Initial: "Good")
        });
    }

    protected override bool ValidateEntry()
    {
        Borrower? borrower = CheckFixStore.FindBorrower(BorrowerId);
        if (borrower == null || !borrower.CanBorrow || DueDate <= DateTime.Today || DueDate > DateTime.Today.AddDays(CheckFixStore.MaximumCheckoutDays))
        {
            MessageBox.Show(this, "Select an eligible borrower and a due date within the current checkout policy.", "Checkout details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
}
