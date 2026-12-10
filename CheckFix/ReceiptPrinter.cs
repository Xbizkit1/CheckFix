using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CheckFix;

internal static class ReceiptPrinter
{
    public static void ShowCheckoutReceipt(IWin32Window owner, LoanRecord loan)
    {
        string body = string.Join(Environment.NewLine,
            "CHECKOUT SLIP",
            "Receipt number: " + loan.ReceiptId,
            "Checkout number: " + loan.CheckoutId,
            "Borrower: " + loan.Borrower + " (" + loan.BorrowerId + ")",
            "",
            "EQUIPMENT",
            "Part: " + loan.Equipment,
            "Asset tag: " + loan.AssetTag,
            "Quantity: " + loan.Quantity,
            "Condition at checkout: " + loan.CheckoutCondition,
            "",
            "ISSUE DETAILS",
            "Issued by: " + loan.IssuingStaff,
            "Checkout date: " + loan.CheckoutDate.ToString("D"),
            "Due date: " + loan.DueDate.ToString("D"),
            "Borrower signature: ______________________________",
            "Staff signature: __________________________________");
        Show(owner, "CheckFix checkout receipt", body);
    }

    public static void ShowPaymentReceipt(IWin32Window owner, PaymentRecord payment)
    {
        LoanRecord? loan = payment.Checkout;
        decimal paidAtTransaction = loan == null ? payment.Amount : CheckFixStore.Payments
            .Where(record => record.CheckoutId == payment.CheckoutId && record.PaymentDate <= payment.PaymentDate)
            .Sum(record => record.Amount);
        decimal balanceAtTransaction = Math.Max(0m, (loan?.Penalty ?? 0m) - paidAtTransaction);
        string body = string.Join(Environment.NewLine,
            "PAYMENT RECEIPT",
            "Receipt number: " + payment.ReceiptNumber,
            "Payment record: " + payment.PaymentId,
            "Date and time: " + payment.PaymentDate.ToString("f"),
            "",
            "RECEIVED FROM",
            "Borrower: " + payment.Borrower + " (" + (loan?.BorrowerId ?? "") + ")",
            "Checkout: " + payment.CheckoutId,
            "Equipment: " + payment.Equipment,
            "",
            "PAYMENT SUMMARY",
            "Amount received: " + payment.Amount.ToString("C2"),
            "Payment method: " + payment.Method,
            "Late fee total: " + (loan?.Penalty ?? 0m).ToString("C2"),
            "Paid to date at transaction: " + paidAtTransaction.ToString("C2"),
            "Balance remaining after transaction: " + balanceAtTransaction.ToString("C2"),
            "Received by: " + payment.ReceivedBy,
            string.IsNullOrWhiteSpace(payment.Note) ? "" : "Note: " + payment.Note,
            "Thank you. Keep this receipt for your records.");
        Show(owner, "CheckFix payment receipt", body);
    }

    private static void Show(IWin32Window owner, string title, string body)
    {
        using PrintDocument document = new() { DocumentName = title };
        document.DefaultPageSettings.Margins = new Margins(55, 55, 55, 55);
        document.PrintPage += (_, e) =>
        {
            using Font heading = new("Segoe UI", 18F, FontStyle.Bold);
            using Font text = new("Segoe UI", 10.5F, FontStyle.Regular);
            using SolidBrush ink = new(Color.FromArgb(29, 45, 67));
            using Pen divider = new(Color.FromArgb(176, 190, 208), 1F);
            e.Graphics.DrawString("CHECKFIX", heading, ink, e.MarginBounds.Left, e.MarginBounds.Top);
            e.Graphics.DrawString(title, text, ink, e.MarginBounds.Left, e.MarginBounds.Top + 34);
            e.Graphics.DrawLine(divider, e.MarginBounds.Left, e.MarginBounds.Top + 62, e.MarginBounds.Right, e.MarginBounds.Top + 62);
            e.Graphics.DrawString(body, text, ink,
                new RectangleF(e.MarginBounds.Left, e.MarginBounds.Top + 76, e.MarginBounds.Width, e.MarginBounds.Height - 76));
            e.HasMorePages = false;
        };

        try
        {
            using PrintPreviewDialog preview = new() { Document = document, Width = 900, Height = 720 };
            preview.ShowDialog(owner);
        }
        catch (Exception ex) when (ex is InvalidPrinterException or ExternalException)
        {
            MessageBox.Show(owner, body + Environment.NewLine + Environment.NewLine +
                "Print preview could not open because Windows has no usable printer interface configured. You can still read this receipt here.",
                title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
