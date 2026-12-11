using System.Globalization;
using System.Net.Http.Json;
using System.Text;
namespace MCPServer.Tools;
public class GameTools(IHttpClientFactory factory)
{
    public async Task<List<GameDto>> GetGamesAsync(CancellationToken ct)
    {
        var client = factory.CreateClient("api");
        return await client.GetFromJsonAsync<List<GameDto>>("/api/internal/games", ct) ?? [];
    }
    public async Task<string> SearchGamesAsync(string query, CancellationToken ct)
    {
        var games = await GetGamesAsync(ct);
        var terms = Normalize(query).Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(x => !StopWords.Contains(x)).ToArray();
        var matches = terms.Length == 0 ? games.Take(15).ToList() : games.Where(g =>
            terms.Any(term => Normalize(g.name).Contains(term) || Normalize(g.platform).Contains(term)
                || Normalize(g.genre).Contains(term) || Normalize(g.publisher).Contains(term))).Take(15).ToList();
        if (matches.Count == 0) return "No se han encontrado videojuegos que coincidan con la consulta.";
        return string.Join("\n", matches.Select(g =>
            $"• {g.name} — {g.platform}; {g.genre}; {g.publisher}; {g.year?.ToString() ?? "año desconocido"}; ventas globales: {g.globalSales:F2} millones."));
    }
    public async Task<string> GetStatsAsync(CancellationToken ct)
    {
        var games = await GetGamesAsync(ct);
        return $"Catálogo: {games.Count} registros; ventas globales acumuladas: {games.Sum(x => x.globalSales):F2} millones; plataformas: {games.Select(x => x.platform).Distinct().Count()}; géneros: {games.Select(x => x.genre).Distinct().Count()}; distribuidoras: {games.Select(x => x.publisher).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Count()}.";
    }
    public async Task<string> GetTopGamesAsync(int limit, CancellationToken ct)
    {
        var games = (await GetGamesAsync(ct)).OrderByDescending(x => x.globalSales).Take(Math.Clamp(limit, 1, 25));
        return string.Join("\n", games.Select((g, i) => $"{i + 1}. {g.name} ({g.platform}) — {g.globalSales:F2} millones."));
    }
    public async Task<string> GetPlatformSalesAsync(CancellationToken ct)
    {
        var games = await GetGamesAsync(ct);
        var lines = games.GroupBy(x => x.platform).Select(g => new { Platform = g.Key, Sales = g.Sum(x => x.globalSales) })
            .OrderByDescending(x => x.Sales).Take(10);
        return string.Join("\n", lines.Select(x => $"• {x.Platform}: {x.Sales:F2} millones."));
    }
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    { "que", "qué", "cual", "cuál", "cuales", "cuáles", "quien", "quién", "videojuego", "videojuegos", "juego", "juegos", "hay", "de", "del", "el", "la", "los", "las", "un", "una", "en", "por", "para", "sobre", "muestra", "dime", "busca", "buscar", "encuentra", "quiero", "favor", "plataforma", "genero", "género", "top", "más", "mas", "vendido", "vendidos" };
    private static string Normalize(string value)
    {
        var decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        foreach (var ch in decomposed) if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) builder.Append(ch);
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
    public record GameDto(int id, string name, string platform, string genre, string publisher, int? year,
        double northAmericaSales, double europeSales, double japanSales, double otherSales, double globalSales);
}
