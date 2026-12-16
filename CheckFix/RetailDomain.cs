using System.ComponentModel;

namespace CheckFix;

<<<<<<< HEAD
/// <summary>Shared in-session records and shop-wide pricing and stock policies.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public static class ShopStore
{
    public static BindingList<ShopCustomer> Customers { get; } = new();
    public static BindingList<CustomerDevice> Devices { get; } = new();
    public static BindingList<RetailSale> Sales { get; } = new();
    public static BindingList<BuybackTransaction> Buybacks { get; } = new();
    public static BindingList<RepairTicket> Repairs { get; } = new();
    public static BindingList<SupplierRecord> Suppliers { get; } = new();
<<<<<<< HEAD
    public static BindingList<PurchaseOrder> PurchaseOrders { get; } = new();
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public static BindingList<StockMovement> StockMovements { get; } = new();
    public static int LowStockThreshold { get; set; } = 2;
    public static decimal TaxRate { get; set; } = 0.12m;
    public static decimal DefaultMarkupRate { get; set; } = 0.18m;
    public static decimal DefaultLaborRate { get; set; } = 500m;
    public static int ServiceWarrantyMonths { get; set; } = 3;
<<<<<<< HEAD
    /// <summary>Retained for existing form initialization; records are loaded only from MySQL.</summary>
    public static void EnsureSeeded() { }
=======
    private static bool seeded;

    public static void EnsureSeeded()
    {
        if (seeded) return;
        seeded = true;
        Customers.Add(new("CUS-001", "Morgan Lee", "morgan.lee@example.org", "555-0101"));
        Customers.Add(new("CUS-002", "Jamie Rivera", "jamie.rivera@example.org", "555-0102"));
        Suppliers.Add(new("SUP-001", "Demo Components Wholesale", "sales@example.org", "555-0201"));
        foreach (var part in CheckFixStore.Parts)
        {
            part.RetailPrice = part.Cost <= 0 ? 0 : decimal.Round(part.Cost * (1 + DefaultMarkupRate), 2);
            part.ReorderThreshold = LowStockThreshold;
            part.Condition = part.Condition is "Sealed" or "New" ? "Brand New" : "Used/Tested";
        }
        foreach (var part in CheckFixStore.Parts) part.Status = "In Stock";
    }

    internal static void MarkLoadedFromDatabase() => seeded = true;

>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public static string NextId(string prefix, IEnumerable<string> ids) => CheckFixStore.NextId(prefix, ids);
    public static ShopCustomer? Customer(string id) => Customers.FirstOrDefault(x => x.CustomerId == id);
    public static int RepairReservedQuantity(string sku) => Repairs
        .Where(ticket => ticket.ApprovalStatus == "Approved" && !ticket.PartsAllocated && ticket.Status is not ("Completed" or "Cancelled"))
        .SelectMany(ticket => ticket.RequestedParts)
        .Where(request => request.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase))
        .Sum(request => request.Quantity);
    public static int AvailableForSale(EquipmentItem part) => Math.Max(0, part.Quantity - RepairReservedQuantity(part.AssetTag));
    public static string AvailableRoles => "Admin / Shop Manager, Cashier / Sales Staff, Technician";
}

<<<<<<< HEAD
public class Customer(string customerId, string name, string email, string phone)
=======
public sealed class ShopCustomer(string customerId, string name, string email, string phone)
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
{
    public string CustomerId { get; } = customerId;
    public string Name { get; set; } = name;
    public string Email { get; set; } = email;
    public string Phone { get; set; } = phone;
    public decimal StoreCredit { get; set; }
}

<<<<<<< HEAD
/// <summary>Compatibility customer type retained for existing forms and persistence mappings.</summary>
/// <summary>Customer identity and the store credit balance available at checkout.</summary>
public sealed class ShopCustomer(string customerId, string name, string email, string phone)
    : Customer(customerId, name, email, phone);

/// <summary>A customer-owned device linked to its owner for repeat repair history.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public sealed class CustomerDevice(string deviceId, string customerId, string deviceType, string make, string model, string serialNumber, string specs)
{
    public string DeviceId { get; } = deviceId;
    public string CustomerId { get; } = customerId;
    public string DeviceType { get; } = deviceType;
    public string Make { get; } = make;
    public string Model { get; } = model;
    public string SerialNumber { get; } = serialNumber;
    public string Specs { get; } = specs;
}

<<<<<<< HEAD
/// <summary>Sale header with totals, customer, cashier, and its itemized sale lines.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public sealed class RetailSale(string saleId, string customerId, string cashier, string paymentMethod, decimal subtotal, decimal discount, decimal tax, DateTime soldAt)
{
    public string SaleId { get; } = saleId;
    public string CustomerId { get; } = customerId;
    public string Cashier { get; } = cashier;
    public string PaymentMethod { get; } = paymentMethod;
    public decimal Subtotal { get; } = subtotal;
    public decimal Discount { get; } = discount;
    public decimal Tax { get; } = tax;
    public decimal Total => Subtotal - Discount + Tax;
    public DateTime SoldAt { get; } = soldAt;
    public BindingList<SaleItem> Items { get; } = new();
}

<<<<<<< HEAD
/// <summary>One serialized product line with sale price, saved cost, and warranty details.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public sealed class SaleItem(string saleItemId, string saleId, string sku, string serialNumber, int quantity, decimal unitPrice, string warrantyExpires)
{
    public string SaleItemId { get; } = saleItemId;
    public string SaleId { get; } = saleId;
    public string Sku { get; } = sku;
    public string SerialNumber { get; } = serialNumber;
    public int Quantity { get; } = quantity;
    public decimal UnitPrice { get; } = unitPrice;
    public decimal UnitCost { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public string WarrantyExpires { get; } = warrantyExpires;
}

public sealed class BuybackTransaction(string buybackId, string customerId, string staff, decimal totalValue, string payoutType, DateTime boughtAt)
{
    public string BuybackId { get; } = buybackId;
    public string CustomerId { get; } = customerId;
    public string Staff { get; } = staff;
    public decimal TotalValue { get; } = totalValue;
    public string PayoutType { get; } = payoutType;
    public DateTime BoughtAt { get; } = boughtAt;
    public BindingList<BuybackItem> Items { get; } = new();
}

public sealed class BuybackItem(string itemId, string buybackId, string name, string category, string serialNumber, string condition, decimal value, bool tested)
{
    public string ItemId { get; } = itemId;
    public string BuybackId { get; } = buybackId;
    public string Name { get; } = name;
    public string Category { get; } = category;
    public string SerialNumber { get; } = serialNumber;
    public string Condition { get; } = condition;
    public decimal Value { get; } = value;
    public bool Tested { get; } = tested;
}

<<<<<<< HEAD
/// <summary>Repair job lifecycle, customer approval, assigned technician, parts, labor, and payment.</summary>
=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public sealed class RepairTicket(string ticketId, string customerId, string deviceId, string symptoms, string intakeCondition, string accessories, decimal diagnosticFee, string technician)
{
    public string TicketId { get; } = ticketId;
    public string CustomerId { get; } = customerId;
    public string DeviceId { get; } = deviceId;
    public string Symptoms { get; } = symptoms;
    public string IntakeCondition { get; } = intakeCondition;
    public string Accessories { get; } = accessories;
    public decimal DiagnosticFee { get; } = diagnosticFee;
    public string Technician { get; set; } = technician;
    public string Status { get; set; } = "Diagnosing";
    public string ApprovalStatus { get; set; } = "Pending Approval";
    public string QuoteApprovalBy { get; set; } = "";
    public string QuoteApprovalChannel { get; set; } = "";
    public string QuoteApprovalNote { get; set; } = "";
    public DateTime? QuoteApprovalAt { get; set; }
    public string Findings { get; set; } = "";
    public decimal LaborHours { get; set; }
    public decimal LaborRate { get; set; } = ShopStore.DefaultLaborRate;
    public decimal ApprovedEstimate { get; set; }
    public bool PartsAllocated { get; set; }
    public bool PaymentComplete { get; set; }
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = "";
    public DateTime? PaidAt { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string ServiceWarrantyExpires { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
<<<<<<< HEAD
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string WorkNotes { get; set; } = "";
=======
    public DateTime? CompletedAt { get; set; }
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public BindingList<RepairPartUsed> PartsUsed { get; } = new();
    public BindingList<RepairPartRequest> RequestedParts { get; } = new();
    public decimal PartsTotal => PartsUsed.Sum(x => x.LineTotal);
    public decimal LaborTotal => LaborHours * LaborRate;
    public decimal Total => DiagnosticFee + PartsTotal + LaborTotal;
    public BindingList<string> TestChecklist { get; } = new();
}

public sealed class RepairPartRequest(string ticketId, string sku, int quantity)
{
    public string TicketId { get; } = ticketId;
    public string Sku { get; } = sku;
    public int Quantity { get; } = quantity;
}

public sealed class RepairPartUsed(string id, string ticketId, string sku, int quantity, decimal unitCost)
{
    public string Id { get; } = id;
    public string TicketId { get; } = ticketId;
    public string Sku { get; } = sku;
    public int Quantity { get; } = quantity;
    public decimal UnitCost { get; } = unitCost;
    public decimal LineTotal => Quantity * UnitCost;
}

public sealed class SupplierRecord(string supplierId, string name, string contactEmail, string phone)
{
    public string SupplierId { get; } = supplierId;
    public string Name { get; set; } = name;
    public string ContactEmail { get; set; } = contactEmail;
    public string Phone { get; set; } = phone;
}

<<<<<<< HEAD
public sealed class PurchaseOrder(string orderId, string supplierId, string createdBy, DateTime orderedAt, DateTime expectedAt)
{
    public string OrderId { get; } = orderId;
    public string SupplierId { get; } = supplierId;
    public string CreatedBy { get; } = createdBy;
    public DateTime OrderedAt { get; } = orderedAt;
    public DateTime ExpectedAt { get; } = expectedAt;
    public string Status { get; set; } = "Open";
    public BindingList<PurchaseOrderLine> Lines { get; } = new();
    public decimal OrderedTotal => Lines.Sum(line => line.Quantity * line.UnitCost);
}

public sealed class PurchaseOrderLine(string lineId, string orderId, string sku, int quantity, decimal unitCost)
{
    public string LineId { get; } = lineId;
    public string OrderId { get; } = orderId;
    public string Sku { get; } = sku;
    public int Quantity { get; } = quantity;
    public int QuantityReceived { get; set; }
    public decimal UnitCost { get; set; } = unitCost;
    public int QuantityRemaining => Math.Max(0, Quantity - QuantityReceived);
}

=======
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
public sealed class StockMovement(string movementId, string sku, string type, int quantity, decimal unitCost, string reference, string recordedBy, DateTime recordedAt)
{
    public string MovementId { get; } = movementId;
    public string Sku { get; } = sku;
    public string Type { get; } = type;
    public int Quantity { get; } = quantity;
    public decimal UnitCost { get; } = unitCost;
    public string Reference { get; } = reference;
    public string RecordedBy { get; } = recordedBy;
    public DateTime RecordedAt { get; } = recordedAt;
}
