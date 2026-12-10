#nullable disable
using System.Windows.Forms;
using System.Drawing;

namespace CheckFix;

public partial class PaymentManagementForm : FeatureFormBase
{
    private readonly UserAccount signedInUser;

    public PaymentManagementForm() : this(null) { }
    public PaymentManagementForm(UserAccount user)
    {
        signedInUser = user;
        InitializeComponent();
        if (DesignTime.IsActive) return;
        CheckFixStore.EnsureSeeded();
        ConfigureFeature("Payments and receipts", "Track full or partial late-fee payments, review balances, and reprint receipts for any checkout.", "Record late fee payment", "Print payment receipt", "Print checkout slip");
        AddTextColumns("Payment ID", "Receipt", "Checkout", "Borrower", "Part", "Date", "Amount", "Method", "Received by", "Note");
        PrimaryButton.Click += RecordPayment;
        SecondaryButton.Click += PrintPaymentReceipt;
        TertiaryButton.Click += PrintCheckoutSlip;
        RefreshPayments();
    }

    private void InitializeComponent() { }

    private void RefreshPayments()
    {
        RecordsGrid.Rows.Clear();
        foreach (PaymentRecord payment in CheckFixStore.Payments.OrderByDescending(p => p.PaymentDate))
            AddRecord(payment.PaymentId, payment.ReceiptNumber, payment.CheckoutId, payment.Borrower, payment.Equipment,
                payment.PaymentDate.ToString("g"), payment.Amount.ToString("C2"), payment.Method, payment.ReceivedBy, payment.Note);
        decimal outstanding = CheckFixStore.Checkouts.Sum(loan => loan.OutstandingPenalty);
        SetNotice($"Payments recorded: {CheckFixStore.Payments.Count}   ·   Outstanding late fees: {outstanding:C2}");
    }

    private void RecordPayment(object sender, EventArgs e)
    {
        using PaymentEntryForm dialog = new(signedInUser.DisplayName);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        LoanRecord loan = CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == dialog.CheckoutId);
        if (loan == null || dialog.Amount <= 0 || dialog.Amount > loan.OutstandingPenalty)
        {
            MessageBox.Show(this, "The checkout balance changed. Refresh and enter an amount within the remaining balance.", "Payment not recorded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        PaymentRecord payment = new(
            CheckFixStore.NextId("PMT-", CheckFixStore.Payments.Select(p => p.PaymentId)),
            loan.CheckoutId, dialog.Amount, dialog.Method, dialog.ReceivedBy, DateTime.Now, dialog.Note);
        CheckFixStore.Payments.Add(payment);
        RefreshPayments();
        ReceiptPrinter.ShowPaymentReceipt(this, payment);
    }

    private void PrintPaymentReceipt(object sender, EventArgs e)
    {
        PaymentRecord payment = SelectedPayment();
        if (payment != null) ReceiptPrinter.ShowPaymentReceipt(this, payment);
    }

    private void PrintCheckoutSlip(object sender, EventArgs e)
    {
        using Form picker = new()
        {
            Text = "Choose a checkout slip",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MinimizeBox = false,
            MaximizeBox = false,
            ClientSize = new Size(540, 150),
            BackColor = NeumorphicTheme.Canvas,
            Font = new Font("Segoe UI", 9F)
        };
        ComboBox checkoutPicker = new() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(24, 54), Size = new Size(492, 30) };
        checkoutPicker.Items.AddRange(CheckFixStore.Checkouts.OrderByDescending(c => c.CheckoutDate)
            .Select(c => new CheckoutOption(c)).Cast<object>().ToArray());
        if (checkoutPicker.Items.Count > 0) checkoutPicker.SelectedIndex = 0;
        picker.Controls.Add(new Label { Text = "Select any recorded checkout to preview its slip.", AutoSize = true, Location = new Point(24, 22) });
        picker.Controls.Add(checkoutPicker);
        Button printButton = new() { Text = "Preview slip", DialogResult = DialogResult.OK, Location = new Point(336, 100), Size = new Size(100, 32), Enabled = checkoutPicker.Items.Count > 0 };
        Button cancelButton = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(444, 100), Size = new Size(72, 32) };
        picker.Controls.Add(printButton); picker.Controls.Add(cancelButton);
        picker.AcceptButton = printButton; picker.CancelButton = cancelButton;
        if (picker.ShowDialog(this) == DialogResult.OK && checkoutPicker.SelectedItem is CheckoutOption option)
            ReceiptPrinter.ShowCheckoutReceipt(this, option.Loan);
    }

    private PaymentRecord SelectedPayment()
    {
        DataGridViewRow row = SelectedRecord();
        return row == null ? null : CheckFixStore.Payments.FirstOrDefault(p => p.PaymentId == Convert.ToString(row.Cells[0].Value));
    }

    private sealed class CheckoutOption(LoanRecord loan)
    {
        public LoanRecord Loan { get; } = loan;
        public override string ToString() => $"{Loan.CheckoutId}  ·  {Loan.Borrower}  ·  {Loan.Equipment}  ·  issued {Loan.CheckoutDate:d}";
    }
}
