using CheckFix.Interface;

namespace CheckFix.DBContext;

/// <summary>MySQL-backed implementation of the CheckFix repository lifecycle.</summary>
public sealed class MySqlCheckFixContext : ICheckFixRepository
{
    public bool IsPersistent => true;

    public async Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        await MySqlPersistence.InitializeSchemaAsync(cancellationToken);
        bool loaded = await MySqlPersistence.LoadAsync(cancellationToken);
        if (!loaded)
        {
            CheckFixStore.EnsureSeeded();
            await MySqlPersistence.SaveAsync(cancellationToken);
        }
        MySqlPersistence.MarkReady(true);
        return true;
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => MySqlPersistence.SaveAsync(cancellationToken);
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => MySqlPersistence.TestConnectionAsync(cancellationToken);
}
