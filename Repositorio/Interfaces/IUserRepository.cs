using Modelo.Entidades;
namespace Repositorio.Interfaces;
public interface IUserRepository
{
    Task<AppUser?> FindByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> AddAsync(AppUser user, CancellationToken ct = default);
}
