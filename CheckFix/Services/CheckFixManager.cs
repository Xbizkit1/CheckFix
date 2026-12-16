using CheckFix.Interface;

namespace CheckFix.Services;

/// <summary>Application service that coordinates the selected CheckFix repository.</summary>
public sealed class CheckFixManager(ICheckFixRepository repository)
{
    public static CheckFixManager? Current { get; private set; }
    public static CheckFixManager CurrentOrInMemory => Current ??= new CheckFixManager(new InMemoryCheckFixRepository());
    public bool IsPersistent => repository.IsPersistent;

    public static void Use(CheckFixManager manager) => Current = manager;
    public static Task SaveCurrentIfPersistentAsync() => Current?.SaveIfPersistentAsync() ?? Task.CompletedTask;

    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default) => repository.InitializeAsync(cancellationToken);
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => repository.TestConnectionAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => repository.SaveAsync(cancellationToken);

    public IReadOnlyList<EquipmentItem> GetEquipmentList()
    {
        CheckFixStore.EnsureSeeded();
        return CheckFixStore.Parts.ToList();
    }

    public EquipmentItem? GetEquipmentBySku(string sku) => CheckFixStore.FindPart(sku);

    public void AddEquipment(EquipmentItem part)
    {
        ArgumentNullException.ThrowIfNull(part);
        CheckFixStore.EnsureSeeded();
        if (string.IsNullOrWhiteSpace(part.AssetTag) || string.IsNullOrWhiteSpace(part.Name))
            throw new ArgumentException("A part SKU and name are required.");
        if (CheckFixStore.FindPart(part.AssetTag) != null)
            throw new InvalidOperationException("That part SKU is already in use.");
        CheckFixStore.Parts.Add(part);
        CheckFixStore.AddCategory(part.Category);
        CheckFixStore.AddLocation(part.Location);
    }

    public IReadOnlyList<Borrower> GetBorrowerList()
    {
        CheckFixStore.EnsureSeeded();
        return CheckFixStore.Borrowers.ToList();
    }

    public Borrower? GetBorrowerById(string borrowerId) => CheckFixStore.FindBorrower(borrowerId);

    public async Task SaveIfPersistentAsync()
    {
        if (IsPersistent) await repository.SaveAsync();
    }
}
