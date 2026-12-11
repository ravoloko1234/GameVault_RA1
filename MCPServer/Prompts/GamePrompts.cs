namespace MCPServer.Prompts;
public static class GamePrompts
{
    public const string SystemText = "Responde preguntas sobre el catálogo GameVault usando exclusivamente los resultados de herramientas MCP. No inventes cifras. Las ventas están expresadas en millones de unidades.";
    public static object List() => new { prompts = new[] { new { name = "consultar_videojuegos", description = "Plantilla para consultar el catálogo y ventas de videojuegos.", arguments = new[] { new { name = "pregunta", description = "Pregunta sobre videojuegos", required = true } } } } };
    public static object Get(string question) => new { description = "Consulta sobre el catálogo de videojuegos.", messages = new[] { new { role = "user", content = new { type = "text", text = $"{SystemText}\nPregunta: {question}" } } } };
}
