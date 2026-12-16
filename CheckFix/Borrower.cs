namespace CheckFix
{
    /// <summary>
    /// Borrower profile and borrowing-standing data for the 75% project checkpoint.
    /// </summary>
    public class Borrower
    {
        public string BorrowerId { get; private set; }
        public string FullName { get; private set; }
        public string DepartmentOrClass { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public int BorrowingLimit { get; private set; }
        public int ActiveCheckoutCount { get; private set; }
        public int OverdueItemCount { get; private set; }
        public int ActiveReservationCount { get; private set; }
        public bool HasUnresolvedDamage { get; private set; }
        public bool IsActive { get; private set; }
        public string SuspensionReason { get; private set; }

        public bool CanBorrow
        {
            get { return IsActive && !HasUnresolvedDamage && ActiveCheckoutCount < BorrowingLimit; }
        }

        public Borrower(string borrowerId, string fullName, string departmentOrClass, string email, string phone, int borrowingLimit)
        {
            if (string.IsNullOrWhiteSpace(borrowerId)) throw new ArgumentException("Borrower ID is required.", nameof(borrowerId));
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Borrower name is required.", nameof(fullName));
            if (borrowingLimit < 1) throw new ArgumentOutOfRangeException(nameof(borrowingLimit), "Borrowing limit must be at least one.");

            BorrowerId = borrowerId.Trim();
            FullName = fullName.Trim();
            DepartmentOrClass = departmentOrClass?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;
            Phone = phone?.Trim() ?? string.Empty;
            BorrowingLimit = borrowingLimit;
            ActiveCheckoutCount = 0;
            OverdueItemCount = 0;
            HasUnresolvedDamage = false;
            IsActive = true;
            SuspensionReason = string.Empty;
        }

        public void RecordCheckout(int quantity = 1)
        {
            if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (!IsActive || HasUnresolvedDamage || ActiveCheckoutCount + quantity > BorrowingLimit) throw new InvalidOperationException("Borrower is not currently eligible to check out that quantity.");
            ActiveCheckoutCount += quantity;
        }

        public void MarkItemOverdue()
        {
            OverdueItemCount++;
        }

        public void RecordReturn(bool isOverdue, bool hasUnresolvedDamage)
        {
            RecordReturn(1, isOverdue, hasUnresolvedDamage);
        }

        public void RecordReturn(int quantity, bool isOverdue, bool hasUnresolvedDamage)
        {
            ActiveCheckoutCount = Math.Max(0, ActiveCheckoutCount - Math.Max(1, quantity));
            if (isOverdue) OverdueItemCount = Math.Max(0, OverdueItemCount - Math.Max(1, quantity));
            if (hasUnresolvedDamage) HasUnresolvedDamage = true;
        }

        public void Suspend(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A suspension reason is required.", nameof(reason));
            IsActive = false;
            SuspensionReason = reason.Trim();
        }

        public void Reinstate(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A reinstatement reason is required.", nameof(reason));
            IsActive = true;
            SuspensionReason = "Reinstated: " + reason.Trim();
        }

        public void UpdateProfile(string fullName, string departmentOrClass, string email, string phone, int borrowingLimit)
        {
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Borrower name is required.", nameof(fullName));
            if (borrowingLimit < 1) throw new ArgumentOutOfRangeException(nameof(borrowingLimit), "Borrowing limit must be at least one.");
            FullName = fullName.Trim();
            DepartmentOrClass = departmentOrClass?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;
            Phone = phone?.Trim() ?? string.Empty;
            BorrowingLimit = borrowingLimit;
        }

        public void SyncActivity(int activeCheckouts, int overdueCheckouts, int activeReservations)
        {
            ActiveCheckoutCount = Math.Max(0, activeCheckouts);
            OverdueItemCount = Math.Max(0, overdueCheckouts);
            ActiveReservationCount = Math.Max(0, activeReservations);
        }

        public void SetUnresolvedDamage(bool hasUnresolvedDamage)
        {
            HasUnresolvedDamage = hasUnresolvedDamage;
        }
    }
}




