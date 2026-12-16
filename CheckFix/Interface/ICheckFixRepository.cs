namespace CheckFix.Interface;

/// <summary>Storage lifecycle contract so the UI workflow can use MySQL or session memory.</summary>
public interface ICheckFixRepository
{
    /// <summary>Indicates whether repository changes survive an application session.</summary>
    bool IsPersistent { get; }
    /// <summary>Creates or validates storage and loads the current application records.</summary>
    Task<bool> InitializeAsync(CancellationToken cancellationToken = default);
    /// <summary>Persists current application records to the selected store.</summary>
    Task SaveAsync(CancellationToken cancellationToken = default);
    /// <summary>Checks whether the configured storage can be reached.</summary>
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
}
