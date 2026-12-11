using System.Text.Json;
using MCPServer.Prompts;
using MCPServer.Resources;
using MCPServer.Tools;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(builder.Configuration["ASPNETCORE_URLS"] ?? "http://0.0.0.0:5090");
var apiKey = builder.Configuration["ApiKey"] ?? "";
builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5080");
    client.DefaultRequestHeaders.Add("X-Internal-Api-Key", apiKey);
});
builder.Services.AddSingleton<GameTools>();
var app = builder.Build();
app.MapPost("/mcp", async (JsonElement request, GameTools tools, CancellationToken ct) =>
{
    var id = request.TryGetProperty("id", out var idValue) ? idValue.Clone() : JsonDocument.Parse("null").RootElement;
    var method = request.TryGetProperty("method", out var methodValue) ? methodValue.GetString() : "";
    object result;
    if (method == "notifications/initialized" || method == "notifications/cancelled") return Results.Accepted();
    if (method == "ping") result = new { };
    else if (method == "initialize") result = new { protocolVersion = "2024-11-05", capabilities = new { tools = new { }, resources = new { }, prompts = new { } }, serverInfo = new { name = "GameVault MCP Server", version = "1.0.0" } };
    else if (method == "tools/list") result = new
    {
        tools = new object[]
        {
            new { name = "search_games", description = "Busca videojuegos por nombre, plataforma, género o distribuidora.", inputSchema = new { type = "object", properties = new { query = new { type = "string" } }, required = new[] { "query" } } },
            new { name = "game_stats", description = "Devuelve estadísticas generales del catálogo de videojuegos.", inputSchema = new { type = "object", properties = new { } } },
            new { name = "top_selling_games", description = "Devuelve los videojuegos con mayores ventas globales.", inputSchema = new { type = "object", properties = new { limit = new { type = "integer", minimum = 1, maximum = 25 } } } },
            new { name = "platform_sales", description = "Compara las ventas globales agregadas por plataforma.", inputSchema = new { type = "object", properties = new { } } }
        }
    };
    else if (method == "tools/call")
    {
        var parameters = request.GetProperty("params");
        var name = parameters.GetProperty("name").GetString();
        var arguments = parameters.TryGetProperty("arguments", out var args) ? args : JsonDocument.Parse("{}").RootElement;
        var limit = arguments.TryGetProperty("limit", out var limitValue) && limitValue.TryGetInt32(out var n) ? n : 10;
        var answer = name switch
        {
            "search_games" => await tools.SearchGamesAsync(arguments.TryGetProperty("query", out var q) ? q.GetString() ?? "" : "", ct),
            "game_stats" => await tools.GetStatsAsync(ct),
            "top_selling_games" => await tools.GetTopGamesAsync(limit, ct),
            "platform_sales" => await tools.GetPlatformSalesAsync(ct),
            _ => null
        };
        if (answer is null) return Results.Json(new { jsonrpc = "2.0", id, error = new { code = -32601, message = "Herramienta no encontrada." } });
        result = new { content = new[] { new { type = "text", text = answer } }, isError = false };
    }
    else if (method == "resources/list") result = GameResources.List();
    else if (method == "resources/read") result = GameResources.Read(request.GetProperty("params").GetProperty("uri").GetString() ?? "");
    else if (method == "prompts/list") result = GamePrompts.List();
    else if (method == "prompts/get") result = GamePrompts.Get(request.GetProperty("params").GetProperty("arguments").GetProperty("pregunta").GetString() ?? "");
    else return Results.Json(new { jsonrpc = "2.0", id, error = new { code = -32601, message = "Método no soportado." } });
    return Results.Json(new { jsonrpc = "2.0", id, result });
});
app.Run();
