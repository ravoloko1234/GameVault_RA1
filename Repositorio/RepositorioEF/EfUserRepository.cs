using Microsoft.EntityFrameworkCore;
using Modelo.Entidades;
using Repositorio.Interfaces;
namespace Repositorio.RepositorioEF;
public class EfUserRepository(GameVaultDbContext db) : IUserRepository
{
    public async Task<AppUser?> FindByUsernameAsync(string username, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        var name = username.Trim();
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == name, ct);
    }

    public async Task<bool> AddAsync(AppUser user, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        if (await db.Users.AnyAsync(x => x.Username == user.Username, ct)) return false;
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
