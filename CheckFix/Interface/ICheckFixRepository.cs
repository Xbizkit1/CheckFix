namespace CheckFix.Interface;

/// <summary>Storage lifecycle contract so the UI workflow can use MySQL or session memory.</summary>
public interface ICheckFixRepository
{
    bool IsPersistent { get; }
    Task<bool> InitializeAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(CancellationToken cancellationToken = default);
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
}
