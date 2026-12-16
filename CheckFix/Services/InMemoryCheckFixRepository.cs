using CheckFix.Interface;

namespace CheckFix.Services;

/// <summary>Fallback repository used when MySQL is not configured.</summary>
public sealed class InMemoryCheckFixRepository : ICheckFixRepository
{
<<<<<<< HEAD
    /// <summary>Memory-only mode does not preserve data after the process exits.</summary>
    public bool IsPersistent => false;
    /// <summary>Initializes the shared in-memory stores without connecting to a database.</summary>
=======
    public bool IsPersistent => false;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        CheckFixStore.EnsureSeeded();
        return Task.FromResult(true);
    }
<<<<<<< HEAD
    /// <summary>Saving is a no-op because records already live only in memory.</summary>
    public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    /// <summary>Reports that the in-memory store is always available.</summary>
=======
    public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);
}
