using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace CheckFix;

/// <summary>Shared in-session records used by CheckFix forms.</summary>
public static class CheckFixStore
{
    public static BindingList<UserAccount> Users { get; } = new();
    public static BindingList<EquipmentItem> Parts { get; } = new();
    public static BindingList<Borrower> Borrowers { get; } = new();
    public static BindingList<ReservationRecord> Reservations { get; } = new();
    public static BindingList<LoanRecord> Checkouts { get; } = new();
    public static BindingList<PaymentRecord> Payments { get; } = new();
    public static BindingList<InventoryEvent> InventoryEvents { get; } = new();
    public static BindingList<ReminderRecord> Reminders { get; } = new();
    public static BindingList<WorkOrder> WorkOrders { get; } = new();
    public static BindingList<string> Categories { get; } = new();
    public static BindingList<string> Locations { get; } = new();
    public static IReadOnlyList<string> GetDepartmentOptions()
    {
        return Users.Select(user => user.Department).Concat(Borrowers.Select(borrower => borrower.DepartmentOrClass))
            .Where(department => !string.IsNullOrWhiteSpace(department))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(department => department, StringComparer.OrdinalIgnoreCase).ToList();
    }
    public static int MaximumCheckoutDays { get; set; } = 14;
    public static int DefaultBorrowingLimit { get; set; } = 5;
    public static decimal DailyOverduePenalty { get; set; } = 0m;

    /// <summary>Retained for existing form initialization; records are loaded only from MySQL.</summary>
    public static void EnsureSeeded() { }
    public static UserAccount? Authenticate(string username, string password)
    {
        return Users.FirstOrDefault(u => u.IsActive && u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) && u.VerifyPassword(password));
    }
    public static Borrower? FindBorrower(string idOrName) => Borrowers.FirstOrDefault(b => b.BorrowerId.Equals(idOrName, StringComparison.OrdinalIgnoreCase) || b.FullName.Equals(idOrName, StringComparison.OrdinalIgnoreCase));
    public static EquipmentItem? FindPart(string sku) => Parts.FirstOrDefault(p => p.AssetTag.Equals(sku, StringComparison.OrdinalIgnoreCase));
    public static void RefreshBorrowerStanding(Borrower borrower)
    {
        List<LoanRecord> active = Checkouts.Where(c => c.BorrowerId == borrower.BorrowerId && c.Status == "Checked Out").ToList();
        int requests = Reservations.Where(r => r.BorrowerId == borrower.BorrowerId && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
        borrower.SyncActivity(active.Sum(c => c.Quantity), active.Where(c => c.DueDate.Date < DateTime.Today).Sum(c => c.Quantity), requests);
        borrower.SetUnresolvedDamage(Checkouts.Any(c => c.BorrowerId == borrower.BorrowerId && (c.Status is "Under Maintenance" or "Lost") && string.IsNullOrWhiteSpace(c.IssueResolution)));
    }
    public static void RecalculatePartStatus(string sku)
    {
        EquipmentItem? part = FindPart(sku);
        if (part == null || part.Status is "Under Maintenance" or "Lost" or "Retired") return;
        int issued = Checkouts.Where(c => c.AssetTag == sku && c.Status == "Checked Out").Sum(c => c.Quantity);
        int reserved = Reservations.Where(r => r.AssetTag == sku && (r.Status == "Requested" || r.Status == "Approved")).Sum(r => r.Quantity);
        if (issued >= part.Quantity) part.Status = "Checked Out";
        else if (reserved > 0) part.Status = "Reserved";
        else part.Status = "Available";
    }
    public static void AddCategory(string value) { if (!string.IsNullOrWhiteSpace(value) && !Categories.Any(c => c.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))) Categories.Add(value.Trim()); }
    public static void AddLocation(string value) { if (!string.IsNullOrWhiteSpace(value) && !Locations.Any(c => c.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))) Locations.Add(value.Trim()); }
    public static void RecordInventoryEvent(string assetTag, string eventType, int quantityDelta, string fromLocation, string toLocation, string reason, string recordedBy)
    {
        InventoryEvents.Add(new InventoryEvent(NextId("EV-", InventoryEvents.Select(item => item.EventId)), assetTag, eventType, quantityDelta,
            fromLocation ?? "", toLocation ?? "", reason ?? "", string.IsNullOrWhiteSpace(recordedBy) ? "Staff" : recordedBy, DateTime.Now));
    }
    public static string NextId(string prefix, IEnumerable<string> existingIds)
    {
        int maximum = existingIds.Select(id => id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && int.TryParse(id.AsSpan(prefix.Length), out int number) ? number : 0).DefaultIfEmpty(0).Max();
        int width = prefix is "R-" or "C-" ? 4 : 3;
        return prefix + (maximum + 1).ToString(new string('0', width), System.Globalization.CultureInfo.InvariantCulture);
    }
}

public abstract class User
{
    private readonly byte[] salt;
    private readonly byte[] passwordHash;
    public string UserId { get; }
    public string Username { get; }
    public string DisplayName { get; }
    public virtual string Role { get; protected set; }
    public string Department { get; }
    public string BorrowerId { get; set; } = "";
    public bool IsActive { get; set; } = true;
    internal string PasswordSaltBase64 => Convert.ToBase64String(salt);
    internal string PasswordHashBase64 => Convert.ToBase64String(passwordHash);

    protected User(string userId, string username, string password, string displayName, string role, string department)
    {
        UserId = userId; Username = username; DisplayName = displayName; Role = NormalizeRole(role); Department = department;
        salt = RandomNumberGenerator.GetBytes(16);
        passwordHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32);
    }

    protected internal User(string userId, string username, string displayName, string role, string department,
        string borrowerId, bool isActive, byte[] passwordSalt, byte[] storedPasswordHash)
    {
        UserId = userId; Username = username; DisplayName = displayName; Role = NormalizeRole(role); Department = department;
        BorrowerId = borrowerId; IsActive = isActive; salt = passwordSalt; passwordHash = storedPasswordHash;
    }

    public bool VerifyPassword(string candidate)
    {
        byte[] candidateHash = Rfc2898DeriveBytes.Pbkdf2(candidate, salt, 120000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(passwordHash, candidateHash);
    }
    private static string NormalizeRole(string role) => role switch
    {
        "Admin / Equipment Manager" => "Admin / Shop Manager",
        "Staff" => "Cashier / Sales Staff",
        _ => role
    };

    public abstract bool CanManageStaff { get; }
    public abstract bool CanManageInventory { get; }
    public abstract bool CanProcessSales { get; }
    public abstract bool CanWorkRepairTickets { get; }
}

/// <summary>Compatibility account type consumed by the existing WinForms screens.</summary>
public class UserAccount : User
{
    public UserAccount(string userId, string username, string password, string displayName, string role, string department)
        : base(userId, username, password, displayName, role, department) { }

    internal UserAccount(string userId, string username, string displayName, string role, string department,
        string borrowerId, bool isActive, byte[] passwordSalt, byte[] storedPasswordHash)
        : base(userId, username, displayName, role, department, borrowerId, isActive, passwordSalt, storedPasswordHash) { }

    public static UserAccount Create(string userId, string username, string password, string displayName, string role, string department) => role switch
    {
        "Admin / Shop Manager" => new Admin(userId, username, password, displayName, department),
        "Cashier / Sales Staff" => new SalesStaff(userId, username, password, displayName, department),
        "Technician" => new Technician(userId, username, password, displayName, department),
        _ => throw new ArgumentException("Choose a supported CheckFix role.", nameof(role))
    };

    internal static UserAccount Restore(string userId, string username, string displayName, string role, string department,
        string borrowerId, bool isActive, byte[] passwordSalt, byte[] storedPasswordHash) => role switch
    {
        "Admin / Shop Manager" => new Admin(userId, username, displayName, department, borrowerId, isActive, passwordSalt, storedPasswordHash),
        "Cashier / Sales Staff" => new SalesStaff(userId, username, displayName, department, borrowerId, isActive, passwordSalt, storedPasswordHash),
        "Technician" => new Technician(userId, username, displayName, department, borrowerId, isActive, passwordSalt, storedPasswordHash),
        _ => new UserAccount(userId, username, displayName, role, department, borrowerId, isActive, passwordSalt, storedPasswordHash)
    };

    public override bool CanManageStaff => Role == "Admin / Shop Manager";
    public override bool CanManageInventory => Role == "Admin / Shop Manager";
    public override bool CanProcessSales => Role is "Admin / Shop Manager" or "Cashier / Sales Staff";
    public override bool CanWorkRepairTickets => Role is "Admin / Shop Manager" or "Cashier / Sales Staff" or "Technician";
}

public sealed class Admin : UserAccount
{
    public Admin(string id, string username, string password, string name, string department)
        : base(id, username, password, name, "Admin / Shop Manager", department) { }
    internal Admin(string id, string username, string name, string department, string borrowerId, bool active, byte[] salt, byte[] hash)
        : base(id, username, name, "Admin / Shop Manager", department, borrowerId, active, salt, hash) { }
}

public sealed class SalesStaff : UserAccount
{
    public SalesStaff(string id, string username, string password, string name, string department)
        : base(id, username, password, name, "Cashier / Sales Staff", department) { }
    internal SalesStaff(string id, string username, string name, string department, string borrowerId, bool active, byte[] salt, byte[] hash)
        : base(id, username, name, "Cashier / Sales Staff", department, borrowerId, active, salt, hash) { }
}

public sealed class Technician : UserAccount
{
    public Technician(string id, string username, string password, string name, string department)
        : base(id, username, password, name, "Technician", department) { }
    internal Technician(string id, string username, string name, string department, string borrowerId, bool active, byte[] salt, byte[] hash)
        : base(id, username, name, "Technician", department, borrowerId, active, salt, hash) { }
}

public sealed class EquipmentItem
{
    public string AssetTag { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string SerialNumber { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal Cost { get; set; }
    public string WarrantyExpiry { get; set; }
    public string Location { get; set; }
    public string Condition { get; set; }
    public string Status { get; set; }
    public int Quantity { get; set; }
    public string PhotoPath { get; set; }
    public string LastAdjustmentReason { get; set; }
    public decimal RetailPrice { get; set; }
    public int ReorderThreshold { get; set; } = 2;
    public string KeySpecs { get; set; } = "";
    public EquipmentItem(string assetTag, string name, string category, string location, string status, string brand, string model)
        : this(assetTag, name, "", category, brand, model, "", DateTime.Today, 0, "", location, "Good", status, 1) { }
    public EquipmentItem(string assetTag, string name, string description, string category, string brand, string model, string serialNumber, DateTime purchaseDate, decimal cost, string warrantyExpiry, string location, string condition, string status, int quantity, string photoPath = "")
    {
        AssetTag = assetTag; Name = name; Description = description; Category = category; Brand = brand; Model = model; SerialNumber = serialNumber;
        PurchaseDate = purchaseDate; Cost = cost; WarrantyExpiry = warrantyExpiry; Location = location; Condition = condition; Status = status;
        Quantity = quantity; PhotoPath = photoPath; LastAdjustmentReason = "";
    }
}

public sealed class ReservationRecord(string requestId, string assetTag, string borrowerId, DateTime pickupDate, DateTime returnDate, string status, int quantity = 1)
{
    public string RequestId { get; } = requestId;
    public string AssetTag { get; } = assetTag;
    public string BorrowerId { get; } = borrowerId;
    public DateTime PickupDate { get; } = pickupDate.Date;
    public DateTime ReturnDate { get; } = returnDate.Date;
    public string Status { get; set; } = status;
    public int Quantity { get; } = quantity;
    public string PartName => CheckFixStore.FindPart(AssetTag)?.Name ?? AssetTag;
    public string BorrowerName => CheckFixStore.Borrowers.FirstOrDefault(b => b.BorrowerId == BorrowerId)?.FullName ?? BorrowerId;
}

public sealed class LoanRecord(string checkoutId, string assetTag, string borrowerId, DateTime checkoutDate, DateTime dueDate, string issuingStaff, string checkoutCondition)
{
    public string CheckoutId { get; } = checkoutId;
    public string AssetTag { get; } = assetTag;
    public string Equipment => CheckFixStore.FindPart(AssetTag)?.Name ?? AssetTag;
    public string BorrowerId { get; } = borrowerId;
    public string Borrower => CheckFixStore.Borrowers.FirstOrDefault(b => b.BorrowerId == BorrowerId)?.FullName ?? BorrowerId;
    public DateTime CheckoutDate { get; } = checkoutDate.Date;
    public DateTime DueDate { get; } = dueDate.Date;
    public string IssuingStaff { get; } = issuingStaff;
    public string CheckoutCondition { get; } = checkoutCondition;
    public string ReceiptId => "SLIP-" + CheckoutId;
    public string ReservationId { get; set; } = "";
    public int Quantity { get; set; } = 1;
    public string Status { get; set; } = "Checked Out";
    public DateTime? ReturnDate { get; set; }
    public string ReturnCondition { get; set; } = "Not returned";
    public string Accessories { get; set; } = "";
    public string IssueNotes { get; set; } = "";
    public string ReturnPhotoPath { get; set; } = "";
    public string IssueResolution { get; set; } = "";
    public decimal Penalty { get; set; }
    public int OverdueDays => Status == "Checked Out" ? Math.Max(0, (DateTime.Today - DueDate).Days) : Math.Max(0, ((ReturnDate ?? DateTime.Today) - DueDate).Days);
    public decimal AmountPaid => CheckFixStore.Payments.Where(p => p.CheckoutId == CheckoutId).Sum(p => p.Amount);
    public decimal OutstandingPenalty => Math.Max(0m, Penalty - AmountPaid);
}

public sealed class PaymentRecord(string paymentId, string checkoutId, decimal amount, string method, string receivedBy, DateTime paymentDate, string note)
{
    public string PaymentId { get; } = paymentId;
    public string CheckoutId { get; } = checkoutId;
    public decimal Amount { get; } = amount;
    public string Method { get; } = method;
    public string ReceivedBy { get; } = receivedBy;
    public DateTime PaymentDate { get; } = paymentDate;
    public string Note { get; } = note;
    public string ReceiptNumber => "PAY-" + (PaymentId.StartsWith("PMT-", StringComparison.OrdinalIgnoreCase) ? PaymentId[4..] : PaymentId);
    public LoanRecord? Checkout => CheckFixStore.Checkouts.FirstOrDefault(c => c.CheckoutId == CheckoutId);
    public string Borrower => Checkout?.Borrower ?? "Unknown borrower";
    public string Equipment => Checkout?.Equipment ?? "Unknown equipment";
}

public sealed class InventoryEvent(string eventId, string assetTag, string eventType, int quantityDelta, string fromLocation, string toLocation, string reason, string recordedBy, DateTime recordedAt)
{
    public string EventId { get; } = eventId;
    public string AssetTag { get; } = assetTag;
    public string EventType { get; } = eventType;
    public int QuantityDelta { get; } = quantityDelta;
    public string FromLocation { get; } = fromLocation;
    public string ToLocation { get; } = toLocation;
    public string Reason { get; } = reason;
    public string RecordedBy { get; } = recordedBy;
    public DateTime RecordedAt { get; } = recordedAt;
}

public sealed class ReminderRecord(string reminderId, string checkoutId, DateTime recordedAt, string recordedBy, string method, string details)
{
    public string ReminderId { get; } = reminderId;
    public string CheckoutId { get; } = checkoutId;
    public DateTime RecordedAt { get; } = recordedAt;
    public string RecordedBy { get; } = recordedBy;
    public string Method { get; } = method;
    public string Details { get; } = details;
}

public sealed class WorkOrder(string workOrderId, string assetTag, string issue, string assignedTo, string status)
{
    public string WorkOrderId { get; } = workOrderId;
    public string AssetTag { get; } = assetTag;
    public string Equipment => CheckFixStore.FindPart(AssetTag)?.Name ?? AssetTag;
    public string Issue { get; } = issue;
    public string AssignedTo { get; set; } = assignedTo;
    public DateTime ReportedOn { get; set; } = DateTime.Today;
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string Status { get; set; } = status;
    public decimal Cost { get; set; }
    public string WorkPerformed { get; set; } = "";
}
