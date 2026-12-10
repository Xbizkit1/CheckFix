#nullable disable
using System.Windows.Forms;
namespace CheckFix
{
    public partial class ReservationCheckoutForm : FeatureFormBase
    {
        private readonly UserAccount currentUser;

        public ReservationCheckoutForm() : this(null) { }
        public ReservationCheckoutForm(UserAccount user)
        {
            InitializeComponent();
            if (DesignTime.IsActive) return;
            CheckFixStore.EnsureSeeded(); currentUser = user;
            ConfigureFeature("Part reservations and issues", "Live PC part availability, borrower eligibility, date conflict checks, approvals, checkout slips, and status history.", "Create request", "Approve / decline", "Check out / cancel");
            AddTextColumns("Request ID", "Part SKU", "PC part", "Borrower", "Pickup", "Return", "Status", "Checkout", "Due", "Issued by", "Condition", "Qty", "Receipt");
            PrimaryButton.Click += CreateRequest; SecondaryButton.Click += ApproveOrDecline; TertiaryButton.Click += CheckoutOrCancel;
            RefreshReservations();
        }

        private void RefreshReservations()
        {
            RecordsGrid.Rows.Clear();
            foreach (ReservationRecord reservation in CheckFixStore.Reservations)
            {
                LoanRecord checkout = CheckFixStore.Checkouts.FirstOrDefault(c => c.ReservationId == reservation.RequestId);
                AddRecord(reservation.RequestId, reservation.AssetTag, reservation.PartName, reservation.BorrowerName,
                    reservation.PickupDate.ToShortDateString(), reservation.ReturnDate.ToShortDateString(), reservation.Status,
                    checkout?.CheckoutDate.ToShortDateString() ?? "", checkout?.DueDate.ToShortDateString() ?? "",
                    checkout?.IssuingStaff ?? "", checkout?.CheckoutCondition ?? "", reservation.Quantity.ToString(), checkout?.ReceiptId ?? "");
            }
        }

        private void CreateRequest(object sender, System.EventArgs e)
        {
            using ReservationRequestForm dialog = new ReservationRequestForm();
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            EquipmentItem part = CheckFixStore.FindPart(dialog.AssetTag);
            Borrower borrower = CheckFixStore.FindBorrower(dialog.BorrowerId);
            if (part == null || borrower == null || !borrower.CanBorrow)
            { MessageBox.Show(this, "Choose a valid part and eligible borrower.", "Request not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!AvailableForDates(part, dialog.PickupDate, dialog.ReturnDate, null, dialog.Quantity))
            { MessageBox.Show(this, "No quantity is available for that part during the selected dates.", "Availability conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            ReservationRecord record = new ReservationRecord(CheckFixStore.NextId("R-", CheckFixStore.Reservations.Select(r => r.RequestId)), part.AssetTag, borrower.BorrowerId, dialog.PickupDate, dialog.ReturnDate, "Requested", dialog.Quantity);
            CheckFixStore.Reservations.Add(record); CheckFixStore.RecalculatePartStatus(part.AssetTag); RefreshReservations(); SetNotice("Reservation saved to shared CheckFix records.");
        }

        private void ApproveOrDecline(object sender, System.EventArgs e)
        {
            ReservationRecord reservation = SelectedReservation(); if (reservation == null) return;
            if (reservation.Status != "Requested") { MessageBox.Show(this, "Only a Requested item can be approved or declined.", "Already processed", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            DialogResult choice = MessageBox.Show(this, "Yes approves, No declines, Cancel leaves it unchanged.", "Process reservation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Yes)
            {
                EquipmentItem part = CheckFixStore.FindPart(reservation.AssetTag);
                Borrower borrower = CheckFixStore.FindBorrower(reservation.BorrowerId);
                int borrowerLoad = CheckFixStore.Reservations.Where(r => r.BorrowerId == reservation.BorrowerId && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
                if (borrower == null || !borrower.CanBorrow || borrower.ActiveCheckoutCount + borrowerLoad > borrower.BorrowingLimit)
                { MessageBox.Show(this, "Borrower is no longer eligible or has reached the checkout/reservation limit.", "Borrower not eligible", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (part == null || !AvailableForDates(part, reservation.PickupDate, reservation.ReturnDate, reservation, reservation.Quantity))
                { MessageBox.Show(this, "The part is no longer available for those dates.", "Availability conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                reservation.Status = "Approved"; CheckFixStore.RecalculatePartStatus(reservation.AssetTag); SetNotice("Reservation approved.");
            }
            else if (choice == DialogResult.No) { reservation.Status = "Declined"; CheckFixStore.RecalculatePartStatus(reservation.AssetTag); SetNotice("Reservation declined."); }
            RefreshReservations();
        }

        private void CheckoutOrCancel(object sender, System.EventArgs e)
        {
            ReservationRecord reservation = SelectedReservation(); if (reservation == null) return;
            if (reservation.Status != "Approved") { MessageBox.Show(this, "Approve the request before checking it out.", "Approval required", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (DateTime.Today < reservation.PickupDate || DateTime.Today > reservation.ReturnDate)
            { MessageBox.Show(this, "Checkout is only allowed during the approved pickup-to-return window.", "Outside reservation dates", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            EquipmentItem part = CheckFixStore.FindPart(reservation.AssetTag);
            Borrower borrower = CheckFixStore.FindBorrower(reservation.BorrowerId);
            int pendingReservations = CheckFixStore.Reservations.Where(r => r.BorrowerId == reservation.BorrowerId && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
            if (part == null || borrower == null || !borrower.CanBorrow || borrower.ActiveCheckoutCount + pendingReservations > borrower.BorrowingLimit || !AvailableForDates(part, DateTime.Today, reservation.ReturnDate, reservation, reservation.Quantity))
            { MessageBox.Show(this, "Part availability or borrower eligibility has changed.", "Checkout blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using PartIssueForm dialog = new PartIssueForm(reservation.BorrowerId, reservation.ReturnDate);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            if (dialog.DueDate > reservation.ReturnDate) { MessageBox.Show(this, "Due date cannot exceed the approved return date.", "Invalid due date", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            LoanRecord loan = new LoanRecord(CheckFixStore.NextId("C-", CheckFixStore.Checkouts.Select(c => c.CheckoutId)), reservation.AssetTag, reservation.BorrowerId, DateTime.Today, dialog.DueDate, currentUser?.DisplayName ?? "Staff", dialog.CheckoutCondition);
            loan.ReservationId = reservation.RequestId;
            loan.Quantity = reservation.Quantity;
            CheckFixStore.Checkouts.Add(loan); borrower.RecordCheckout(loan.Quantity); reservation.Status = "Checked Out"; CheckFixStore.RecalculatePartStatus(part.AssetTag);
            RefreshReservations(); SetNotice("Checkout, staff, condition, due date, and receipt saved to shared records.");
            ReceiptPrinter.ShowCheckoutReceipt(this, loan);
        }

        private bool AvailableForDates(EquipmentItem part, DateTime pickup, DateTime due, ReservationRecord excluded, int requestedQuantity)
        {
            if (part.Status is "Retired" or "Lost" or "Under Maintenance") return false;
            int occupied = CheckFixStore.Reservations.Where(r => r != excluded && r.AssetTag == part.AssetTag && (r.Status == "Requested" || r.Status == "Approved") && pickup.Date <= r.ReturnDate && r.PickupDate <= due.Date).Sum(r => r.Quantity);
            occupied += CheckFixStore.Checkouts.Where(c => c.AssetTag == part.AssetTag && c.Status == "Checked Out" && pickup.Date <= c.DueDate && c.CheckoutDate <= due.Date).Sum(c => c.Quantity);
            return occupied + requestedQuantity <= part.Quantity;
        }

        private ReservationRecord SelectedReservation()
        {
            DataGridViewRow row = SelectedRecord();
            return row == null ? null : CheckFixStore.Reservations.FirstOrDefault(r => r.RequestId == Convert.ToString(row.Cells[0].Value));
        }
    }
}
