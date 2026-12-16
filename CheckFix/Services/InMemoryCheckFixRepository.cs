using CheckFix.Interface;

namespace CheckFix.Services;

/// <summary>Fallback repository used when MySQL is not configured.</summary>
public sealed class InMemoryCheckFixRepository : ICheckFixRepository
{
    /// <summary>Memory-only mode does not preserve data after the process exits.</summary>
    public bool IsPersistent => false;
    /// <summary>Initializes the shared in-memory stores without connecting to a database.</summary>
    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        CheckFixStore.EnsureSeeded();
        return Task.FromResult(true);
    }
    /// <summary>Saving is a no-op because records already live only in memory.</summary>
    public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    /// <summary>Reports that the in-memory store is always available.</summary>
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);
}
