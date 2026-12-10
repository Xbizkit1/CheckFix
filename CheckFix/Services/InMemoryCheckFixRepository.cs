using CheckFix.Interface;

namespace CheckFix.Services;

/// <summary>Fallback repository used when MySQL is not configured.</summary>
public sealed class InMemoryCheckFixRepository : ICheckFixRepository
{
    public bool IsPersistent => false;
    public Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        CheckFixStore.EnsureSeeded();
        return Task.FromResult(true);
    }
    public Task SaveAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);
}
