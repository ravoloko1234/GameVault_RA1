using System.Data;
using Modelo.Entidades;
using Repositorio.Interfaces;
namespace Repositorio.RepositorioDataSet;

/// <summary>Repositorio desconectado basado en DataSet. Los registros viven mientras está activa la API.</summary>
public class DataSetGameRepository : IGameRepository
{
    private readonly DataSet data = new("GameVault");
    private readonly DataTable table;
    private int nextId = 1;

    public DataSetGameRepository()
    {
        table = new DataTable("Games");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Platform", typeof(string));
        table.Columns.Add("Genre", typeof(string));
        table.Columns.Add("Publisher", typeof(string));
        table.Columns.Add("Year", typeof(int));
        table.Columns.Add("NorthAmericaSales", typeof(double));
        table.Columns.Add("EuropeSales", typeof(double));
        table.Columns.Add("JapanSales", typeof(double));
        table.Columns.Add("OtherSales", typeof(double));
        table.Columns.Add("GlobalSales", typeof(double));
        table.PrimaryKey = [table.Columns["Id"]!];
        data.Tables.Add(table);
        Seed();
    }

    private void Seed()
    {
        AddRow(new Game { Name = "Wii Sports", Platform = "Wii", Genre = "Sports", Publisher = "Nintendo", Year = 2006, NorthAmericaSales = 41.49, EuropeSales = 29.02, JapanSales = 3.77, OtherSales = 8.46, GlobalSales = 82.74 });
        AddRow(new Game { Name = "Super Mario Bros.", Platform = "NES", Genre = "Platform", Publisher = "Nintendo", Year = 1985, NorthAmericaSales = 29.08, EuropeSales = 3.58, JapanSales = 6.81, OtherSales = 0.77, GlobalSales = 40.24 });
        AddRow(new Game { Name = "Mario Kart Wii", Platform = "Wii", Genre = "Racing", Publisher = "Nintendo", Year = 2008, NorthAmericaSales = 15.85, EuropeSales = 12.88, JapanSales = 3.79, OtherSales = 3.31, GlobalSales = 35.82 });
        AddRow(new Game { Name = "Grand Theft Auto V", Platform = "PS3", Genre = "Action", Publisher = "Take-Two Interactive", Year = 2013, NorthAmericaSales = 7.01, EuropeSales = 9.27, JapanSales = 0.97, OtherSales = 4.14, GlobalSales = 21.40 });
    }

    private void AddRow(Game game)
    {
        var row = table.NewRow();
        row["Id"] = game.Id == 0 ? nextId++ : game.Id;
        row["Name"] = game.Name;
        row["Platform"] = game.Platform;
        row["Genre"] = game.Genre;
        row["Publisher"] = game.Publisher;
        row["Year"] = game.Year.HasValue ? game.Year.Value : DBNull.Value;
        row["NorthAmericaSales"] = game.NorthAmericaSales;
        row["EuropeSales"] = game.EuropeSales;
        row["JapanSales"] = game.JapanSales;
        row["OtherSales"] = game.OtherSales;
        row["GlobalSales"] = game.GlobalSales;
        table.Rows.Add(row);
        if (game.Id == 0) game.Id = (int)row["Id"];
        else nextId = Math.Max(nextId, game.Id + 1);
    }

    private static Game Map(DataRow row) => new()
    {
        Id = (int)row["Id"], Name = (string)row["Name"], Platform = (string)row["Platform"],
        Genre = (string)row["Genre"], Publisher = (string)row["Publisher"],
        Year = row.IsNull("Year") ? null : (int)row["Year"],
        NorthAmericaSales = (double)row["NorthAmericaSales"], EuropeSales = (double)row["EuropeSales"],
        JapanSales = (double)row["JapanSales"], OtherSales = (double)row["OtherSales"], GlobalSales = (double)row["GlobalSales"]
    };

    public Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Game>>(table.AsEnumerable().Select(Map).OrderByDescending(x => x.GlobalSales).ToList());

    public Task<Game?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(table.Rows.Find(id) is DataRow row ? Map(row) : null);

    public Task<Game> AddAsync(Game game, CancellationToken ct = default)
    {
        AddRow(game);
        return Task.FromResult(game);
    }

    public Task<bool> UpdateAsync(Game game, CancellationToken ct = default)
    {
        var row = table.Rows.Find(game.Id);
        if (row is null) return Task.FromResult(false);
        row["Name"] = game.Name; row["Platform"] = game.Platform; row["Genre"] = game.Genre;
        row["Publisher"] = game.Publisher; row["Year"] = game.Year.HasValue ? game.Year.Value : DBNull.Value;
        row["NorthAmericaSales"] = game.NorthAmericaSales; row["EuropeSales"] = game.EuropeSales;
        row["JapanSales"] = game.JapanSales; row["OtherSales"] = game.OtherSales; row["GlobalSales"] = game.GlobalSales;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var row = table.Rows.Find(id);
        if (row is null) return Task.FromResult(false);
        table.Rows.Remove(row);
        return Task.FromResult(true);
    }

    public Task<int> ImportAsync(IEnumerable<Game> games, CancellationToken ct = default)
    {
        var count = 0;
        foreach (var game in games) { ct.ThrowIfCancellationRequested(); AddRow(game); count++; }
        return Task.FromResult(count);
    }
}
