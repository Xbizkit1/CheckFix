using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace CheckFix;

/// <summary>Shared in-session records used by CheckFix forms.</summary>
public static class CheckFixStore
{
<<<<<<< HEAD
=======
    private static bool seeded;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
<<<<<<< HEAD
        return Users.Select(user => user.Department).Concat(Borrowers.Select(borrower => borrower.DepartmentOrClass))
=======
        string[] common = ["Administration", "IT Department", "PC Build Lab", "Parts Operations", "Parts Desk", "Repair Bench"];
        return common.Concat(Users.Select(user => user.Department)).Concat(Borrowers.Select(borrower => borrower.DepartmentOrClass))
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
            .Where(department => !string.IsNullOrWhiteSpace(department))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(department => department, StringComparer.OrdinalIgnoreCase).ToList();
    }
    public static int MaximumCheckoutDays { get; set; } = 14;
    public static int DefaultBorrowingLimit { get; set; } = 5;
    public static decimal DailyOverduePenalty { get; set; } = 0m;

<<<<<<< HEAD
    /// <summary>Retained for existing form initialization; records are loaded only from MySQL.</summary>
    public static void EnsureSeeded() { }
    public static UserAccount? Authenticate(string username, string password)
    {
        return Users.FirstOrDefault(u => u.IsActive && u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) && u.VerifyPassword(password));
=======
    public static void EnsureSeeded()
    {
        if (seeded) return;
        seeded = true;
        Users.Add(new("U-001", "manager", "checkfix123", "Alex Morgan", "Admin / Equipment Manager", "Parts Operations"));
        Users.Add(new("U-002", "staff", "checkfix123", "Jordan Lee", "Cashier / Sales Staff", "Sales Counter"));
        Users.Add(new("U-003", "tech", "checkfix123", "Casey Park", "Technician", "Repair Bench"));
        Borrowers.Add(new("TEAM-1001", "Morgan Lee", "PC Build Lab", "morgan.lee@example.org", "555-0101", 3));
        Borrowers.Add(new("TEAM-1002", "Jamie Rivera", "Repair Bench", "jamie.rivera@example.org", "555-0102", 2));
        Borrowers.Add(new("TEAM-1003", "Taylor Brooks", "Parts Desk", "taylor.brooks@example.org", "555-0103", 4));
        foreach (string category in new[] { "CPU", "GPU", "Motherboard", "RAM", "Cooler", "SSD", "PSU", "PC Case", "Fans", "Peripherals" }) AddCategory(category);
        foreach (string location in new[] { "CPU shelf A1", "GPU shelf B2", "Motherboard shelf C1", "Memory shelf D1", "Cooling shelf E2", "Storage shelf F1", "Power shelf G1", "Case rack H1", "Repair bench" }) AddLocation(location);
        Parts.Add(new("CPU-1001", "AMD Ryzen 7 7800X3D", "8-core AM5 desktop processor", "CPU", "AMD", "7800X3D", "AMD-78X3D-01", new DateTime(2025,1,12), 449m, "2028-01-12", "CPU shelf A1", "Sealed", "Available", 3, "Assets/ProductImages/ryzen-7-7800x3d.jpg"));
        Parts.Add(new("GPU-2040", "MSI GeForce RTX 4070 SUPER", "12GB graphics card", "GPU", "MSI", "Ventus 2X", "MSI-4070S-08", new DateTime(2025,2,6), 699m, "2028-02-06", "GPU shelf B2", "Good", "Checked Out", 1, "Assets/ProductImages/msi-rtx-4070-super.jpg"));
        Parts.Add(new("MB-3012", "MSI MAG B650 Tomahawk WiFi", "AM5 ATX motherboard", "Motherboard", "MSI", "B650 Tomahawk", "MSI-B650-22", new DateTime(2024,11,14), 219m, "2027-11-14", "Motherboard shelf C1", "Sealed", "Available", 2, "Assets/ProductImages/msi-mag-b650-tomahawk-wifi.png"));
        Parts.Add(new("RAM-4032", "G.Skill Trident Z5 Neo 32GB", "DDR5 6000 2x16GB kit", "RAM", "G.Skill", "F5-6000J3038F16GX2", "GSK-32-6000-03", new DateTime(2025,4,2), 119m, "Lifetime", "Memory shelf D1", "Sealed", "Available", 5, "Assets/ProductImages/gskill-trident-z5-neo.jpg"));
        Parts.Add(new("CL-5001", "DeepCool AK620 CPU cooler", "Dual tower air cooler", "Cooler", "DeepCool", "AK620", "DPC-AK620-10", new DateTime(2024,9,22), 65m, "2027-09-22", "Repair bench", "Fan noise", "Under Maintenance", 1, "Assets/ProductImages/deepcool-ak620.png"));
        Parts.Add(new("SSD-6002", "Samsung 990 PRO 2TB", "M.2 NVMe PCIe 4.0 SSD", "SSD", "Samsung", "MZ-V9P2T0", "SAM-990P-02", new DateTime(2025,3,21), 169m, "2030-03-21", "Storage shelf F1", "Sealed", "Available", 4, "Assets/ProductImages/samsung-990-pro-2tb.jpg"));
        Parts.Add(new("PSU-7002", "Corsair RM850x Shift", "850W 80+ Gold modular PSU", "PSU", "Corsair", "RM850x Shift", "COR-RM850-07", new DateTime(2024,12,19), 159m, "2027-12-19", "Power shelf G1", "Good", "Reserved", 2, "Assets/ProductImages/corsair-rm850x-shift.jpg"));
        Parts.Add(new("CASE-8005", "Lian Li Lancool 216", "ATX airflow mid tower", "PC Case", "Lian Li", "216RX", "LL-216-05", new DateTime(2025,5,10), 99m, "2027-05-10", "Case rack H1", "Good", "Available", 2, "Assets/ProductImages/lian-li-lancool-216.jpg"));
        AddExpandedProducts();
        Parts.Clear();
        Parts.Add(new("CPU-1001", "AMD Ryzen 7 7800X3D", "8-core AM5 desktop processor", "CPU", "AMD", "7800X3D", "AMD-78X3D-01", new DateTime(2025,1,12), 449m, "36 months", "CPU shelf A1", "Brand New", "In Stock", 3, "Assets/ProductImages/ryzen-7-7800x3d.jpg"));
        Parts.Add(new("GPU-2040", "MSI GeForce RTX 4070 SUPER", "12GB graphics card", "GPU", "MSI", "Ventus 2X", "MSI-4070S-08", new DateTime(2025,2,6), 699m, "36 months", "GPU shelf B2", "Brand New", "In Stock", 1, "Assets/ProductImages/msi-rtx-4070-super.jpg"));
        Parts.Add(new("MB-3012", "MSI MAG B650 Tomahawk WiFi", "AM5 ATX motherboard", "Motherboard", "MSI", "B650 Tomahawk", "MSI-B650-22", new DateTime(2024,11,14), 219m, "36 months", "Motherboard shelf C1", "Open Box", "In Stock", 2, "Assets/ProductImages/msi-mag-b650-tomahawk-wifi.png"));
        Parts.Add(new("RAM-4032", "G.Skill Trident Z5 Neo 32GB", "DDR5 6000 2x16GB kit", "RAM", "G.Skill", "F5-6000J3038F16GX2", "GSK-32-6000-03", new DateTime(2025,4,2), 119m, "Lifetime", "Memory shelf D1", "Brand New", "In Stock", 5, "Assets/ProductImages/gskill-trident-z5-neo.jpg"));
        Parts.Add(new("CL-5001", "DeepCool AK620 CPU cooler", "Dual tower air cooler", "Cooler", "DeepCool", "AK620", "DPC-AK620-10", new DateTime(2024,9,22), 65m, "24 months", "Repair bench", "Refurbished", "In Stock", 1, "Assets/ProductImages/deepcool-ak620.png"));
        Parts.Add(new("SSD-6002", "Samsung 990 PRO 2TB", "M.2 NVMe PCIe 4.0 SSD", "Storage", "Samsung", "MZ-V9P2T0", "SAM-990P-02", new DateTime(2025,3,21), 169m, "60 months", "Storage shelf F1", "Brand New", "In Stock", 4, "Assets/ProductImages/samsung-990-pro-2tb.jpg"));
        Parts.Add(new("PSU-7002", "Corsair RM850x Shift", "850W 80+ Gold modular PSU", "PSU", "Corsair", "RM850x Shift", "COR-RM850-07", new DateTime(2024,12,19), 159m, "36 months", "Power shelf G1", "Used/Tested", "In Stock", 2, "Assets/ProductImages/corsair-rm850x-shift.jpg"));
        Parts.Add(new("CASE-8005", "Lian Li Lancool 216", "ATX airflow mid tower", "Case", "Lian Li", "216RX", "LL-216-05", new DateTime(2025,5,10), 99m, "24 months", "Case rack H1", "Open Box", "In Stock", 2, "Assets/ProductImages/lian-li-lancool-216.jpg"));
        AddExpandedProducts();
        ShopStore.EnsureSeeded();
    }
    public static void AddExpandedProducts()
    {
        EquipmentItem[] additional =
        [
            new("CPU-1002", "AMD Ryzen 5 7600", "Illustrative sample 6-core AM5 desktop processor", "CPU", "AMD", "Ryzen 5 7600", "DEMO-CPU-1002", new DateTime(2025,6,1), 199m, "3 years", "CPU shelf A1", "Good", "Available", 2, "Assets/ProductImages/cpu-ryzen5-7600.png"),
            new("CPU-1003", "Intel Core i5 Desktop Processor", "Illustrative sample desktop processor", "CPU", "Intel", "Core i5 Demo", "DEMO-CPU-1003", new DateTime(2025,6,1), 249m, "3 years", "CPU shelf A2", "Good", "Available", 2, "Assets/ProductImages/cpu-intel-i5.png"),
            new("GPU-2041", "ASUS Dual GeForce RTX Graphics Card", "Illustrative sample graphics card", "GPU", "ASUS", "Dual RTX Demo", "DEMO-GPU-2041", new DateTime(2025,6,1), 599m, "3 years", "GPU shelf B2", "Good", "Available", 2, "Assets/ProductImages/gpu-asus-dual.png"),
            new("GPU-2042", "Sapphire Radeon RX Graphics Card", "Illustrative sample graphics card", "GPU", "Sapphire", "Pulse RX Demo", "DEMO-GPU-2042", new DateTime(2025,6,1), 499m, "2 years", "GPU shelf B3", "Good", "Available", 1, "Assets/ProductImages/gpu-sapphire-pulse.png"),
            new("MB-3013", "ASUS TUF B650-PLUS WiFi", "AM5 ATX motherboard", "Motherboard", "ASUS", "TUF B650-PLUS", "DEMO-MB-3013", new DateTime(2025,6,1), 189m, "3 years", "Motherboard shelf C1", "Good", "Available", 2, "Assets/ProductImages/motherboard-asus-tuf.png"),
            new("RAM-4033", "Kingston Fury Beast 32GB DDR5", "DDR5 desktop memory kit", "RAM", "Kingston", "Fury Beast Demo", "DEMO-RAM-4033", new DateTime(2025,6,1), 89m, "Lifetime", "Memory shelf D1", "Good", "Available", 4, "Assets/ProductImages/ram-kingston-fury.png"),
            new("SSD-6003", "WD Black SN850X 1TB", "M.2 NVMe solid state drive", "SSD", "Western Digital", "SN850X 1TB", "DEMO-SSD-6003", new DateTime(2025,6,1), 99m, "5 years", "Storage shelf F1", "Good", "Available", 3, "Assets/ProductImages/ssd-wd-black.png"),
            new("PSU-7003", "Seasonic Focus GX 750W", "80 Plus Gold modular power supply", "PSU", "Seasonic", "Focus GX-750", "DEMO-PSU-7003", new DateTime(2025,6,1), 119m, "10 years", "Power shelf G1", "Good", "Available", 2, "Assets/ProductImages/psu-seasonic-focus.png"),
            new("CASE-8006", "Fractal Design Pop Air", "ATX airflow PC case", "PC Case", "Fractal Design", "Pop Air", "DEMO-CASE-8006", new DateTime(2025,6,1), 89m, "2 years", "Case rack H1", "Good", "Available", 2, "Assets/ProductImages/case-fractal-pop.png"),
            new("MON-9001", "Dell 27-inch IPS Monitor", "Illustrative 1440p workstation display", "Peripherals", "Dell", "Monitor Demo 27", "DEMO-MON-9001", new DateTime(2025,6,1), 229m, "3 years", "Display shelf I1", "Good", "Available", 2, "Assets/ProductImages/monitor-dell-27.png"),
            new("KB-9002", "Logitech Mechanical Keyboard", "Illustrative USB mechanical keyboard", "Peripherals", "Logitech", "Keyboard Demo", "DEMO-KB-9002", new DateTime(2025,6,1), 79m, "2 years", "Peripherals shelf J1", "Good", "Available", 3, "Assets/ProductImages/keyboard-logitech.png"),
            new("MOUSE-9003", "Razer Gaming Mouse", "Illustrative wired gaming mouse", "Peripherals", "Razer", "Mouse Demo", "DEMO-MOUSE-9003", new DateTime(2025,6,1), 49m, "2 years", "Peripherals shelf J1", "Good", "Available", 3, "Assets/ProductImages/mouse-razer.png")
        ];
        foreach (EquipmentItem part in additional)
        {
            if (FindPart(part.AssetTag) != null) continue;
            Parts.Add(part);
            AddCategory(part.Category);
            AddLocation(part.Location);
        }
    }
    internal static void MarkLoadedFromDatabase() => seeded = true;

    public static void EnsureProductImagePaths()
    {
        var defaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["CPU-1001"] = "Assets/ProductImages/ryzen-7-7800x3d.jpg",
            ["GPU-2040"] = "Assets/ProductImages/msi-rtx-4070-super.jpg",
            ["MB-3012"] = "Assets/ProductImages/msi-mag-b650-tomahawk-wifi.png",
            ["RAM-4032"] = "Assets/ProductImages/gskill-trident-z5-neo.jpg",
            ["CL-5001"] = "Assets/ProductImages/deepcool-ak620.png",
            ["SSD-6002"] = "Assets/ProductImages/samsung-990-pro-2tb.jpg",
            ["PSU-7002"] = "Assets/ProductImages/corsair-rm850x-shift.jpg",
            ["CASE-8005"] = "Assets/ProductImages/lian-li-lancool-216.jpg"
        };
        foreach (EquipmentItem part in Parts)
            if (string.IsNullOrWhiteSpace(part.PhotoPath) && defaults.TryGetValue(part.AssetTag, out string? path)) part.PhotoPath = path;
    }

    public static UserAccount? Authenticate(string username, string password, string role)
    {
        EnsureSeeded();
        return Users.FirstOrDefault(u => u.IsActive && u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) && u.VerifyPassword(password) && u.Role == role);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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

<<<<<<< HEAD
public abstract class User
=======
public sealed class UserAccount
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
{
    private readonly byte[] salt;
    private readonly byte[] passwordHash;
    public string UserId { get; }
    public string Username { get; }
    public string DisplayName { get; }
<<<<<<< HEAD
    public virtual string Role { get; protected set; }
=======
    public string Role { get; }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public string Department { get; }
    public string BorrowerId { get; set; } = "";
    public bool IsActive { get; set; } = true;
    internal string PasswordSaltBase64 => Convert.ToBase64String(salt);
    internal string PasswordHashBase64 => Convert.ToBase64String(passwordHash);

<<<<<<< HEAD
    protected User(string userId, string username, string password, string displayName, string role, string department)
=======
    public UserAccount(string userId, string username, string password, string displayName, string role, string department)
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    {
        UserId = userId; Username = username; DisplayName = displayName; Role = NormalizeRole(role); Department = department;
        salt = RandomNumberGenerator.GetBytes(16);
        passwordHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32);
    }

<<<<<<< HEAD
    protected internal User(string userId, string username, string displayName, string role, string department,
=======
    internal UserAccount(string userId, string username, string displayName, string role, string department,
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
<<<<<<< HEAD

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
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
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
