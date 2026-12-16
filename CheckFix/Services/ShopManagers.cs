using System.Text.RegularExpressions;

namespace CheckFix.Services;

/// <summary>Centralized stock queries, reorder logic, and auditable inventory operations.</summary>
public sealed class InventoryManager
{
    public IReadOnlyList<EquipmentItem> SearchParts(string? query = null, string? category = null, string? brand = null)
    {
        IEnumerable<EquipmentItem> parts = CheckFixStore.Parts;
        if (!string.IsNullOrWhiteSpace(category) && category != "All categories")
            parts = parts.Where(part => part.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(brand) && brand != "All brands")
            parts = parts.Where(part => part.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query))
        {
            string term = query.Trim();
            parts = parts.Where(part => new[] { part.AssetTag, part.Name, part.Description, part.Category,
                part.Brand, part.Model, part.KeySpecs, part.SerialNumber, part.Location }
                .Any(value => value.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }
        return parts.OrderBy(part => part.Name, StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public decimal SuggestedUnitCost(decimal retailPrice) => ShopStore.DefaultMarkupRate <= 0
        ? retailPrice
        : decimal.Round(retailPrice / (1m + ShopStore.DefaultMarkupRate), 2, MidpointRounding.AwayFromZero);

    public void RecordStockMovement(EquipmentItem part, string type, int quantity, decimal unitCost, string reference, string actor)
    {
        ArgumentNullException.ThrowIfNull(part);
        ShopStore.StockMovements.Add(new StockMovement(
            ShopStore.NextId("SM-", ShopStore.StockMovements.Select(item => item.MovementId)),
            part.AssetTag, type, quantity, unitCost, reference, actor, DateTime.Now));
    }

    public IEnumerable<EquipmentItem> LowStockParts() => CheckFixStore.Parts
        .Where(part => part.Quantity <= part.ReorderThreshold).OrderBy(part => part.Quantity);
}

/// <summary>POS pricing and stock rules shared by the checkout UI.</summary>
public sealed class SalesManager
{
    public int AvailableToSell(EquipmentItem part) => ShopStore.AvailableForSale(part);
    public bool CanSell(EquipmentItem part, int quantity) => quantity > 0 && quantity <= AvailableToSell(part)
        && part.Condition != "For Parts/Defective"
        && part.Status is not ("Retired" or "Defective" or "Lost" or "Under Maintenance");
    public decimal DiscountFor(decimal subtotal) => subtotal >= 8000m
        ? decimal.Round(subtotal * 0.15m, 2, MidpointRounding.AwayFromZero) : 0m;
    public decimal TaxFor(decimal subtotal, decimal discount) => decimal.Round(Math.Max(0m, subtotal - discount) * ShopStore.TaxRate, 2, MidpointRounding.AwayFromZero);
}

/// <summary>Buyback acceptance rules shared by the trade-in workflow.</summary>
public sealed class BuybackManager
{
    public bool CanAddToRetailStock(bool tested, string condition) => tested
        && !condition.Equals("For Parts/Defective", StringComparison.OrdinalIgnoreCase);
    public decimal SuggestedRetailPrice(decimal buybackValue) =>
        decimal.Round(buybackValue * (1m + ShopStore.DefaultMarkupRate), 2, MidpointRounding.AwayFromZero);
}

/// <summary>Repair quote, assignment, and approval state rules.</summary>
public sealed class RepairManager
{
    public bool CanPerformWork(RepairTicket ticket) => ticket.ApprovalStatus == "Approved"
        && ticket.Status is "In Repair" or "Quality Testing";
    public decimal Estimate(RepairTicket ticket) => ticket.DiagnosticFee + ticket.LaborHours * ticket.LaborRate
        + ticket.RequestedParts.Sum(request => (CheckFixStore.FindPart(request.Sku)?.Cost ?? 0m) * request.Quantity);
    public bool CanAllocate(RepairTicket ticket) => ticket.ApprovalStatus == "Approved"
        && ticket.RequestedParts.All(request => CheckFixStore.FindPart(request.Sku) is { } part && part.Quantity >= request.Quantity);
}

/// <summary>Shared report queries so dashboard and export calculations use the same definitions.</summary>
public sealed class ReportManager
{
    public decimal GrossProfit(IEnumerable<RetailSale> sales) => sales.Sum(sale => sale.Subtotal - sale.Discount
        - sale.Items.Sum(item => (item.UnitCost > 0 ? item.UnitCost : CheckFixStore.FindPart(item.Sku)?.Cost ?? 0m) * item.Quantity));
    public IEnumerable<RepairTicket> OverdueRepairs(DateTime today) => ShopStore.Repairs
        .Where(ticket => ticket.Status is not ("Completed" or "Cancelled") && ticket.DueDate.HasValue && ticket.DueDate.Value.Date < today.Date);
}

/// <summary>Checks common PC compatibility keys when catalog specifications provide them.</summary>
public sealed class CompatibilityManager
{
    private static readonly Regex SocketPattern = new(@"\bsocket\s*[:= -]+\s*([a-z0-9.+-]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex MemoryPattern = new(@"\bDDR\s*([345])\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public IReadOnlyList<string> Check(IEnumerable<EquipmentItem> selectedParts)
    {
        EquipmentItem[] parts = selectedParts.DistinctBy(part => part.AssetTag, StringComparer.OrdinalIgnoreCase).ToArray();
        List<string> issues = new();
        EquipmentItem[] cpus = parts.Where(part => part.Category.Contains("CPU", StringComparison.OrdinalIgnoreCase)
            || part.Category.Contains("Processor", StringComparison.OrdinalIgnoreCase)).ToArray();
        EquipmentItem[] boards = parts.Where(part => part.Category.Contains("Motherboard", StringComparison.OrdinalIgnoreCase)
            || part.Category.Equals("Mainboard", StringComparison.OrdinalIgnoreCase)).ToArray();
        EquipmentItem[] memory = parts.Where(part => part.Category.Contains("RAM", StringComparison.OrdinalIgnoreCase)
            || part.Category.Contains("Memory", StringComparison.OrdinalIgnoreCase)).ToArray();

        foreach (EquipmentItem cpu in cpus)
        foreach (EquipmentItem board in boards)
        {
            string? cpuSocket = Capture(SocketPattern, cpu.KeySpecs);
            string? boardSocket = Capture(SocketPattern, board.KeySpecs);
            if (cpuSocket != null && boardSocket != null && !cpuSocket.Equals(boardSocket, StringComparison.OrdinalIgnoreCase))
                issues.Add($"{cpu.Name} socket {cpuSocket} does not match {board.Name} socket {boardSocket}.");
        }
        foreach (EquipmentItem ram in memory)
        foreach (EquipmentItem board in boards)
        {
            string? ramGeneration = Capture(MemoryPattern, ram.KeySpecs);
            string? boardGeneration = Capture(MemoryPattern, board.KeySpecs);
            if (ramGeneration != null && boardGeneration != null && !ramGeneration.Equals(boardGeneration, StringComparison.OrdinalIgnoreCase))
                issues.Add($"{ram.Name} uses {ramGeneration}, while {board.Name} lists {boardGeneration}.");
        }
        return issues;
    }

    private static string? Capture(Regex pattern, string value)
    {
        Match match = pattern.Match(value ?? "");
        if (!match.Success) return null;
        return pattern == MemoryPattern ? "DDR" + match.Groups[1].Value : match.Groups[1].Value;
    }
}
