using Microsoft.EntityFrameworkCore;
namespace Repositorio.RepositorioEF;

/// <summary>Aplica las migraciones Code First la primera vez que se usa MySQL.</summary>
public static class MySqlDatabaseInitializer
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static volatile bool migrated;

    public static async Task EnsureMigratedAsync(GameVaultDbContext db, CancellationToken ct)
    {
        if (migrated) return;
        await Gate.WaitAsync(ct);
        try
        {
            if (!migrated)
            {
                await db.Database.MigrateAsync(ct);
                migrated = true;
            }
        }
        finally { Gate.Release(); }
    }
}
