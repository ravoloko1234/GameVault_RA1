using Microsoft.EntityFrameworkCore;
using Modelo.Entidades;
using Repositorio.Interfaces;
namespace Repositorio.RepositorioEF;
public class EfGameRepository(GameVaultDbContext db) : IGameRepository
{
    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        return await db.Games.AsNoTracking().OrderByDescending(x => x.GlobalSales).ThenBy(x => x.Name).ToListAsync(ct);
    }
    public async Task<Game?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        return await db.Games.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
    }
    public async Task<Game> AddAsync(Game game, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        db.Games.Add(game); await db.SaveChangesAsync(ct); return game;
    }
    public async Task<bool> UpdateAsync(Game game, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        var current = await db.Games.FindAsync([game.Id], ct);
        if (current is null) return false;
        db.Entry(current).CurrentValues.SetValues(game);
        await db.SaveChangesAsync(ct); return true;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        var game = await db.Games.FindAsync([id], ct);
        if (game is null) return false;
        db.Games.Remove(game); await db.SaveChangesAsync(ct); return true;
    }
    public async Task<int> ImportAsync(IEnumerable<Game> games, CancellationToken ct = default)
    {
        await MySqlDatabaseInitializer.EnsureMigratedAsync(db, ct);
        var list = games.ToList();
        await db.Games.AddRangeAsync(list, ct);
        await db.SaveChangesAsync(ct);
        return list.Count;
    }
}
