#nullable disable
using System.Windows.Forms;
using System.ComponentModel;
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
        bool isDesignMode = LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        if (!isDesignMode) CheckFixStore.EnsureSeeded();
        ConfigureFeature("Payments and receipts", "Track full or partial late-fee payments, review balances, and reprint receipts for any checkout.", "Record late fee payment", "Print payment receipt", "Print checkout slip");
        AddTextColumns("Payment ID", "Receipt", "Checkout", "Borrower", "Part", "Date", "Amount", "Method", "Received by", "Note");
        PrimaryButton.Click += RecordPayment;
        SecondaryButton.Click += PrintPaymentReceipt;
        TertiaryButton.Click += PrintCheckoutSlip;
        if (isDesignMode) SetNotice("Designer preview · recorded payments load when the application opens.");
        else RefreshPayments();
    }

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
        using PaymentEntryForm dialog = new(signedInUser?.DisplayName ?? "Staff");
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
        LoanRecord[] loans = CheckFixStore.Checkouts.OrderByDescending(c => c.CheckoutDate).ToArray();
        if (loans.Length == 0) { MessageBox.Show(this, "There are no checkout slips to preview.", "No checkout history", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        string[] options = loans.Select(c => $"{c.CheckoutId}  ·  {c.Borrower}  ·  {c.Equipment}  ·  issued {c.CheckoutDate:d}").ToArray();
        if (EntryDialogForm.TryShow(this, "Choose checkout slip", out var values, new EntryField("checkout", "Checkout record — Select the borrower and part whose issue receipt you need to preview.", "choice", options)))
        {
            LoanRecord loan = CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == values["checkout"].Split(' ')[0]);
            if (loan != null) ReceiptPrinter.ShowCheckoutReceipt(this, loan);
        }
    }

    private PaymentRecord SelectedPayment()
    {
        DataGridViewRow row = SelectedRecord();
        return row == null ? null : CheckFixStore.Payments.FirstOrDefault(p => p.PaymentId == Convert.ToString(row.Cells[0].Value));
    }

}
