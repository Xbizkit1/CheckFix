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

    public static void ShowRetailReceipt(IWin32Window owner, RetailSale sale)
    {
        ShopCustomer? customer = ShopStore.Customer(sale.CustomerId);
        string body = string.Join(Environment.NewLine,
            "RETAIL SALES RECEIPT", "Sale: " + sale.SaleId,
            "Date: " + sale.SoldAt.ToString("f"),
            "Customer: " + (customer?.Name ?? sale.CustomerId),
            "Cashier: " + sale.Cashier, "",
            "ITEMS", string.Join(Environment.NewLine, sale.Items.Select(item =>
                $"{item.Sku}  SN {item.SerialNumber}  Qty {item.Quantity}  {item.LineTotal:C2}  Warranty: {item.WarrantyExpires}")), "",
            "Subtotal: " + sale.Subtotal.ToString("C2"), "Discount: " + sale.Discount.ToString("C2"),
            "Tax: " + sale.Tax.ToString("C2"), "TOTAL: " + sale.Total.ToString("C2"),
            "Payment: " + sale.PaymentMethod, "Thank you for shopping with CheckFix.");
        Show(owner, "CheckFix retail receipt", body);
    }

    public static void ShowRepairReceipt(IWin32Window owner, RepairTicket ticket)
    {
        CustomerDevice? device = ShopStore.Devices.FirstOrDefault(item => item.DeviceId == ticket.DeviceId);
        string body = string.Join(Environment.NewLine,
            "REPAIR INVOICE / SERVICE WARRANTY", "Invoice: " + ticket.InvoiceNumber,
            "Ticket: " + ticket.TicketId, "Date: " + (ticket.PaidAt?.ToString("f") ?? ""),
            "Customer: " + (ShopStore.Customer(ticket.CustomerId)?.Name ?? ticket.CustomerId),
            "Device: " + (device == null ? ticket.DeviceId : $"{device.Make} {device.Model} / {device.SerialNumber}"), "Technician: " + ticket.Technician,
            "Customer approval: " + ticket.QuoteApprovalBy + " via " + ticket.QuoteApprovalChannel,
            "Approval recorded: " + ticket.QuoteApprovalAt?.ToString("f"), "",
            "Parts: " + ticket.PartsTotal.ToString("C2"), "Labor: " + ticket.LaborTotal.ToString("C2"),
            "Diagnostics: " + ticket.DiagnosticFee.ToString("C2"), "TOTAL PAID: " + ticket.AmountPaid.ToString("C2"),
            "Payment: " + ticket.PaymentMethod, "Service warranty through: " + ticket.ServiceWarrantyExpires,
            "Quality checklist:", string.Join(Environment.NewLine, ticket.TestChecklist.Select(item => "• " + item)));
        Show(owner, "CheckFix repair invoice", body);
    }

<<<<<<< HEAD
    public static void ShowRepairJobSheet(IWin32Window owner, RepairTicket ticket)
    {
        CustomerDevice? device = ShopStore.Devices.FirstOrDefault(item => item.DeviceId == ticket.DeviceId);
        string body = string.Join(Environment.NewLine,
            "REPAIR JOB SHEET", "Ticket: " + ticket.TicketId,
            "Opened: " + ticket.CreatedAt.ToString("f"), "Target completion: " + (ticket.DueDate?.ToString("d") ?? "Unscheduled"),
            "Customer: " + (ShopStore.Customer(ticket.CustomerId)?.Name ?? ticket.CustomerId),
            "Contact: " + ShopStore.Customer(ticket.CustomerId)?.Phone,
            "Device: " + (device == null ? ticket.DeviceId : $"{device.DeviceType}: {device.Make} {device.Model} / {device.SerialNumber}"),
            "Technician: " + ticket.Technician, "Status: " + ticket.Status,
            "Customer-reported symptoms: " + ticket.Symptoms, "Condition at intake: " + ticket.IntakeCondition,
            "Accessories received: " + ticket.Accessories, "Diagnostic findings: " + ticket.Findings,
            "Quote approval: " + ticket.ApprovalStatus + (string.IsNullOrWhiteSpace(ticket.QuoteApprovalBy) ? "" : $" by {ticket.QuoteApprovalBy} via {ticket.QuoteApprovalChannel}"),
            "Approved estimate: " + ticket.ApprovedEstimate.ToString("C2"), "Parts requested:",
            string.Join(Environment.NewLine, ticket.RequestedParts.Select(part => $"{part.Sku} × {part.Quantity}")),
            "Parts allocated:", string.Join(Environment.NewLine, ticket.PartsUsed.Select(part => $"{part.Sku} × {part.Quantity}")),
            "Technician work notes:", ticket.WorkNotes,
            "Quality checklist:", string.Join(Environment.NewLine, ticket.TestChecklist.Select(item => "• " + item)));
        Show(owner, "CheckFix repair job sheet", body);
    }

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public static void ShowBuybackReceipt(IWin32Window owner, BuybackTransaction transaction)
    {
        string body = string.Join(Environment.NewLine,
            "BUYBACK / TRADE-IN RECEIPT", "Transaction: " + transaction.BuybackId,
            "Date: " + transaction.BoughtAt.ToString("f"),
            "Customer: " + (ShopStore.Customer(transaction.CustomerId)?.Name ?? transaction.CustomerId),
            "Staff: " + transaction.Staff, "",
            string.Join(Environment.NewLine, transaction.Items.Select(item =>
                $"{item.Name} / {item.Category}  SN {item.SerialNumber}  {item.Condition}  {item.Value:C2}  Tested: {(item.Tested ? "Yes" : "No")}")),
            "", "Total value: " + transaction.TotalValue.ToString("C2"),
            "Payout: " + transaction.PayoutType, "Keep this receipt for your records.");
        Show(owner, "CheckFix buyback receipt", body);
    }

    private static void Show(IWin32Window owner, string title, string body)
    {
        using PrintDocument document = new() { DocumentName = title };
        document.DefaultPageSettings.Margins = new Margins(55, 55, 55, 55);
        document.PrintPage += (_, e) =>
        {
            Graphics? graphics = e.Graphics;
            if (graphics == null) { e.HasMorePages = false; return; }
            using Font heading = new("Segoe UI", 18F, FontStyle.Bold);
            using Font text = new("Segoe UI", 10.5F, FontStyle.Regular);
            using SolidBrush ink = new(Color.FromArgb(29, 45, 67));
            using Pen divider = new(Color.FromArgb(176, 190, 208), 1F);
            graphics.DrawString("CHECKFIX", heading, ink, e.MarginBounds.Left, e.MarginBounds.Top);
            graphics.DrawString(title, text, ink, e.MarginBounds.Left, e.MarginBounds.Top + 34);
            graphics.DrawLine(divider, e.MarginBounds.Left, e.MarginBounds.Top + 62, e.MarginBounds.Right, e.MarginBounds.Top + 62);
            graphics.DrawString(body, text, ink,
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
