using System.Data;
using Modelo.Entidades;
using Repositorio.Interfaces;
namespace Repositorio.RepositorioDataSet;

/// <summary>Usuarios en memoria (DataSet). Se pierden al reiniciar la API.</summary>
public class DataSetUserRepository : IUserRepository
{
    private readonly DataTable table = new("Users");
    private readonly Lock sync = new();
    private int nextId = 1;

    public DataSetUserRepository()
    {
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Username", typeof(string));
        table.Columns.Add("PasswordHash", typeof(string));
        table.Columns.Add("Role", typeof(string));
        table.PrimaryKey = [table.Columns["Id"]!];
        new DataSet("GameVaultUsers").Tables.Add(table);
    }

    public Task<AppUser?> FindByUsernameAsync(string username, CancellationToken ct = default)
    {
        lock (sync)
        {
            var row = FindRow(username);
            return Task.FromResult<AppUser?>(row is null ? null : new AppUser
            {
                Id = row.Field<int>("Id"),
                Username = row.Field<string>("Username")!,
                PasswordHash = row.Field<string>("PasswordHash")!,
                Role = row.Field<string>("Role")!
            });
        }
    }

    public Task<bool> AddAsync(AppUser user, CancellationToken ct = default)
    {
        lock (sync)
        {
            if (FindRow(user.Username) is not null) return Task.FromResult(false);
            user.Id = nextId++;
            table.Rows.Add(user.Id, user.Username, user.PasswordHash, user.Role);
            return Task.FromResult(true);
        }
    }

    private DataRow? FindRow(string username) => table.AsEnumerable()
        .FirstOrDefault(r => string.Equals(r.Field<string>("Username"), username.Trim(), StringComparison.OrdinalIgnoreCase));
}
