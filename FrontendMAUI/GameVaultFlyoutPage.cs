namespace FrontendMAUI;

/// <summary>
/// Menú de navegación MAUI entre las pantallas Master, Detail (a través del catálogo)
/// y MCP, manteniendo el mismo cliente HTTP autenticado durante la sesión.
/// </summary>
public class GameVaultFlyoutPage : FlyoutPage
{
    private readonly HttpClient api;

    public GameVaultFlyoutPage(HttpClient client)
    {
        api = client;
        FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
        Title = "GameVault";

        var catalogButton = new Button { Text = "Catálogo de videojuegos", HorizontalOptions = LayoutOptions.Fill };
        catalogButton.Clicked += (_, _) => NavigateToCatalog();

        var mcpButton = new Button { Text = "Consultas MCP / IA", HorizontalOptions = LayoutOptions.Fill };
        mcpButton.Clicked += (_, _) => NavigateToMcp();

        var menu = new VerticalStackLayout
        {
            Padding = new Thickness(18, 30),
            Spacing = 14,
            Children =
            {
                new Label
                {
                    Text = "GAMEVAULT",
                    FontSize = 24,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#24365B")
                },
                new Label { Text = "MENÚ DE NAVEGACIÓN", FontSize = 12, TextColor = Colors.Gray },
                catalogButton,
                mcpButton
            }
        };

        Flyout = new ContentPage
        {
            Title = "Menú",
            BackgroundColor = Color.FromArgb("#F3F5FA"),
            Content = menu
        };
        Detail = new NavigationPage(new GamesPage(api));
    }

    private void NavigateToCatalog()
    {
        Detail = new NavigationPage(new GamesPage(api));
        IsPresented = false;
    }

    private void NavigateToMcp()
    {
        Detail = new NavigationPage(new McpPage(api));
        IsPresented = false;
    }
}
