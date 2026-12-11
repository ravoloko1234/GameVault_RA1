using Modelo.Entidades;
namespace Repositorio.Interfaces;
public interface IGameRepository
{
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default);
    Task<Game?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Game> AddAsync(Game game, CancellationToken ct = default);
    Task<bool> UpdateAsync(Game game, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<int> ImportAsync(IEnumerable<Game> games, CancellationToken ct = default);
}
