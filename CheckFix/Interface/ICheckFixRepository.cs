namespace CheckFix.Interface;

/// <summary>Storage lifecycle contract so the UI workflow can use MySQL or session memory.</summary>
public interface ICheckFixRepository
{
<<<<<<< HEAD
    /// <summary>Indicates whether repository changes survive an application session.</summary>
    bool IsPersistent { get; }
    /// <summary>Creates or validates storage and loads the current application records.</summary>
    Task<bool> InitializeAsync(CancellationToken cancellationToken = default);
    /// <summary>Persists current application records to the selected store.</summary>
    Task SaveAsync(CancellationToken cancellationToken = default);
    /// <summary>Checks whether the configured storage can be reached.</summary>
=======
    bool IsPersistent { get; }
    Task<bool> InitializeAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(CancellationToken cancellationToken = default);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
}
