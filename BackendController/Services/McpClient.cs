using System.Net.Http.Json;
using System.Text.Json;
namespace BackendController.Services;

/// <summary>Cliente HTTP/JSON-RPC para inicializar MCP y ejecutar herramientas del servidor.</summary>
public class McpClient(HttpClient http)
{
    public async Task<string> AskAsync(string prompt, CancellationToken ct)
    {
        var text = prompt.ToLowerInvariant();
        var stats = text.Contains("cuántos") || text.Contains("cuantos") || text.Contains("total")
            || text.Contains("estadística") || text.Contains("estadistica")
            || text.Contains("ventas globales") || text.Contains("suma de ventas");
        var top = text.Contains("top") || text.Contains("más vendido") || text.Contains("mas vendido")
            || text.Contains("más ventas") || text.Contains("mas ventas") || text.Contains("mayor venta");
        var platformSales = text.Contains("ventas por plataforma") || text.Contains("comparar plataformas")
            || text.Contains("plataformas con más ventas") || text.Contains("plataformas con mas ventas")
            || text.Contains("plataforma con más ventas") || text.Contains("plataforma con mas ventas")
            || (text.Contains("plataforma") && text.Contains("ventas"));

        if (stats) return await CallToolAsync("game_stats", new { }, ct);
        if (top) return await CallToolAsync("top_selling_games", new { limit = 10 }, ct);
        if (platformSales) return await CallToolAsync("platform_sales", new { }, ct);
        return await CallToolAsync("search_games", new { query = prompt }, ct);
    }

    public async Task<string> CallToolAsync(string toolName, object arguments, CancellationToken ct)
    {
        // MCP lifecycle: initialize -> notifications/initialized -> tools/call.
        var initialize = new
        {
            jsonrpc = "2.0",
            id = 1,
            method = "initialize",
            @params = new
            {
                protocolVersion = "2024-11-05",
                capabilities = new { },
                clientInfo = new { name = "GameVault MCP Client", version = "1.0.0" }
            }
        };
        using (var response = await http.PostAsJsonAsync("/mcp", initialize, ct))
            response.EnsureSuccessStatusCode();

        using (var response = await http.PostAsJsonAsync("/mcp",
            new { jsonrpc = "2.0", method = "notifications/initialized" }, ct))
            response.EnsureSuccessStatusCode();

        var call = new
        {
            jsonrpc = "2.0",
            id = 2,
            method = "tools/call",
            @params = new { name = toolName, arguments }
        };
        using var result = await http.PostAsJsonAsync("/mcp", call, ct);
        result.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await result.Content.ReadAsStringAsync(ct));
        if (document.RootElement.TryGetProperty("error", out var error))
            throw new InvalidOperationException(error.ToString());

        return document.RootElement.GetProperty("result").GetProperty("content")[0]
            .GetProperty("text").GetString() ?? "Sin resultados.";
    }
}
