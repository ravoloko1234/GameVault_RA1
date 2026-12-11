using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BackendController.Options;
using Microsoft.Extensions.Options;
namespace BackendController.Services;

/// <summary>
/// Primero intenta resolver por reglas. Solo las peticiones que no encajan se envían al LLM,
/// que selecciona una herramienta MCP; los datos siguen siendo consultados por el servidor MCP.
/// </summary>
public class NaturalLanguageRouter(
    McpClient mcp,
    IOptions<McpOptions> mcpOptions,
    IOptions<LlmOptions> llmOptions,
    HttpClient http)
{
    public async Task<(string answer, string route)> AskAsync(string prompt, CancellationToken ct)
    {
        var text = prompt.ToLowerInvariant();
        string[] ruleTerms =
        [
            "buscar", "videojuego", "videojuegos", "juego", "juegos", "plataforma", "plataformas",
            "consola", "género", "genero", "editor", "publisher", "cuántos", "cuantos",
            "total", "top", "más vendido", "mas vendido", "ventas globales",
            "ventas por plataforma", "comparar plataformas"
        ];

        // Route 1: deterministic rules always have priority.
        if (ruleTerms.Any(text.Contains))
            return (await mcp.AskAsync(prompt, ct), "Enrutador basado en reglas → MCP");

        // Route 2: when no rule matches, the configured LLM classifies the request
        // and selects one of the MCP tools. MCP remains the data-access layer.
        var llm = llmOptions.Value;
        if (mcpOptions.Value.Router.Equals("LLM", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(llm.BaseUrl)
            && !string.IsNullOrWhiteSpace(llm.ApiKey))
        {
            (string Tool, object Arguments) toolSelection;
            try
            {
                toolSelection = await SelectMcpToolAsync(prompt, llm, ct);
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidOperationException)
            {
                var fallback = await mcp.AskAsync(prompt, ct);
                return (fallback, "MCP de respaldo (el LLM no respondió con una selección válida)");
            }
            var answer = await mcp.CallToolAsync(toolSelection.Tool, toolSelection.Arguments, ct);
            return (answer, $"Enrutador basado en LLM → MCP ({toolSelection.Tool})");
        }

        // Explicit fallback for environments where the LLM is not configured.
        return (await mcp.AskAsync(prompt, ct), "MCP de respaldo (LLM no configurado)");
    }

    private async Task<(string Tool, object Arguments)> SelectMcpToolAsync(
        string prompt, LlmOptions options, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post,
            options.BaseUrl.TrimEnd('/') + "/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        request.Content = JsonContent.Create(new
        {
            model = options.Model,
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "Eres un enrutador de consultas para GameVault. Debes elegir exactamente una herramienta MCP: " +
                              "search_games (argumentos: query:string), game_stats (sin argumentos), " +
                              "top_selling_games (argumentos: limit:integer entre 1 y 25), " +
                              "platform_sales (sin argumentos). Devuelve exclusivamente un objeto JSON sin markdown con " +
                              "las propiedades tool y arguments. No inventes datos y no respondas a la pregunta. " +
                              "Si se solicita una comparación de plataformas, usa platform_sales; si se solicita un ranking, " +
                              "usa top_selling_games; si se solicitan cifras globales, usa game_stats; para el resto, search_games."
                },
                new { role = "user", content = prompt }
            }
        });

        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        using var completion = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var content = completion.RootElement.GetProperty("choices")[0]
            .GetProperty("message").GetProperty("content").GetString() ?? "";
        content = content.Trim();
        if (content.StartsWith("```", StringComparison.Ordinal))
        {
            content = content.Replace("```json", "", StringComparison.OrdinalIgnoreCase)
                             .Replace("```", "").Trim();
        }

        try
        {
            using var selection = JsonDocument.Parse(content);
            var root = selection.RootElement;
            var tool = root.TryGetProperty("tool", out var toolElement)
                ? toolElement.GetString() ?? "search_games"
                : "search_games";
            using var emptyArguments = JsonDocument.Parse("{}");
            var args = root.TryGetProperty("arguments", out var argumentElement)
                       && argumentElement.ValueKind == JsonValueKind.Object
                ? argumentElement
                : emptyArguments.RootElement;

            return tool switch
            {
                "game_stats" => ("game_stats", new { }),
                "platform_sales" => ("platform_sales", new { }),
                "top_selling_games" => ("top_selling_games", new
                {
                    limit = args.TryGetProperty("limit", out var limit) && limit.TryGetInt32(out var n)
                        ? Math.Clamp(n, 1, 25) : 10
                }),
                "search_games" => ("search_games", new
                {
                    query = args.TryGetProperty("query", out var query) && !string.IsNullOrWhiteSpace(query.GetString())
                        ? query.GetString()! : prompt
                }),
                _ => ("search_games", new { query = prompt })
            };
        }
        catch (JsonException)
        {
            // If the provider returns malformed JSON, preserve functionality via MCP search.
            return ("search_games", new { query = prompt });
        }
    }
}
