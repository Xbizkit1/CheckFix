namespace CheckFix;

/// <summary>Late-fee payment details rendered in the shared entry form.</summary>
public class PaymentEntryForm : EntryDialogForm
{
    private readonly string receivedBy;
    private readonly Dictionary<string, LoanRecord> checkouts;

    public string CheckoutId => Value("checkout").Split(' ')[0];
    public decimal Amount => decimal.TryParse(Value("amount"), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out decimal amount) ? amount : 0m;
    public string Method => Value("method");
    public string Note => Value("note");
    public string ReceivedBy => receivedBy;

    public PaymentEntryForm() : this("Staff") { }

    public PaymentEntryForm(string staffName)
    {
        CheckFixStore.EnsureSeeded();
        receivedBy = string.IsNullOrWhiteSpace(staffName) ? "Staff" : staffName;
        LoanRecord[] loans = CheckFixStore.Checkouts.Where(loan => loan.OutstandingPenalty >= 0.01m).OrderBy(loan => loan.Borrower).ToArray();
        checkouts = loans.ToDictionary(loan => loan.CheckoutId, StringComparer.OrdinalIgnoreCase);
        string[] options = loans.Length == 0 ? new[] { "No outstanding late fees" } : loans.Select(loan => $"{loan.CheckoutId}  ·  {loan.Borrower}  ·  {loan.Equipment}  ·  {loan.OutstandingPenalty:C2} due").ToArray();
        decimal largestBalance = Math.Max(0.01m, loans.Select(loan => loan.OutstandingPenalty).DefaultIfEmpty(0.01m).Max());
        decimal firstBalance = loans.Length == 0 ? 0.01m : loans[0].OutstandingPenalty;
        Configure("Record late-fee payment", new EntryField[]
        {
            new("checkout", "Checkout being paid — Select the loan record with the outstanding late-fee balance.", "choice", options),
            new("amount", "Amount received — Enter the payment amount; it cannot exceed the remaining balance.", "decimal", Minimum: 0.01m, Maximum: largestBalance, Initial: firstBalance.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            new("method", "Payment method — Choose how the payment was received at the counter.", "choice", new[] { "Cash", "Card", "Digital Wallet", "Other" }),
            new("note", "Payment note — Optional reference, transaction number, or explanation for this payment.", "multiline")
        });
        if (Inputs["checkout"] is ComboBox checkoutInput && Inputs["amount"] is NumericUpDown amountInput)
            checkoutInput.SelectedIndexChanged += (_, _) =>
            {
                if (checkouts.TryGetValue(CheckoutId, out LoanRecord? loan))
                {
                    amountInput.Maximum = Math.Max(amountInput.Minimum, loan.OutstandingPenalty);
                    if (amountInput.Value > amountInput.Maximum) amountInput.Value = amountInput.Maximum;
                }
            };
    }

    protected override bool ValidateEntry()
    {
        if (!checkouts.TryGetValue(CheckoutId, out LoanRecord? loan) || Amount <= 0 || Amount > loan.OutstandingPenalty)
        {
            MessageBox.Show(this, "Choose a checkout with an outstanding late fee and enter an amount no greater than its current balance.", "Payment not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }
}
