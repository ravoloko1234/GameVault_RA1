namespace MCPServer.Resources;
public static class GameResources
{
    public const string OverviewUri = "gamevault://catalog/overview";
    public static object List() => new { resources = new[] { new { uri = OverviewUri, name = "Resumen del catálogo de videojuegos", description = "Campos y unidades del catálogo GameVault.", mimeType = "text/plain" } } };
    public static object Read(string uri) => uri == OverviewUri
        ? new { contents = new[] { new { uri, mimeType = "text/plain", text = "GameVault gestiona videojuegos con nombre, plataforma, género, distribuidora, año y ventas regionales. Las ventas de Video Game Sales se expresan en millones de unidades." } } }
        : new { contents = Array.Empty<object>() };
}
