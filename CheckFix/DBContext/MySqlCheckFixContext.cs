using CheckFix.Interface;

namespace CheckFix.DBContext;

/// <summary>MySQL-backed implementation of the CheckFix repository lifecycle.</summary>
public sealed class MySqlCheckFixContext : ICheckFixRepository
{
<<<<<<< HEAD
    /// <summary>MySQL is persistent storage across application launches.</summary>
    public bool IsPersistent => true;

    /// <summary>Creates the schema, loads saved records, and marks the database ready.</summary>
=======
    public bool IsPersistent => true;

>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public async Task<bool> InitializeAsync(CancellationToken cancellationToken = default)
    {
        await MySqlPersistence.InitializeSchemaAsync(cancellationToken);
        bool loaded = await MySqlPersistence.LoadAsync(cancellationToken);
<<<<<<< HEAD
        MySqlPersistence.MarkReady(true);
        return loaded;
    }

    /// <summary>Writes the current shared application state to MySQL.</summary>
    public Task SaveAsync(CancellationToken cancellationToken = default) => MySqlPersistence.SaveAsync(cancellationToken);
    /// <summary>Tests whether MySQL accepts a connection.</summary>
=======
        if (!loaded)
        {
            CheckFixStore.EnsureSeeded();
            await MySqlPersistence.SaveAsync(cancellationToken);
        }
        MySqlPersistence.MarkReady(true);
        return true;
    }

    public Task SaveAsync(CancellationToken cancellationToken = default) => MySqlPersistence.SaveAsync(cancellationToken);
>>>>>>> a1123f4e5745edb4f61c8e0d5bdecad1fbaf9721
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default) => MySqlPersistence.TestConnectionAsync(cancellationToken);
}
