using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace FrontendMAUI;
public class LoginPage : ContentPage
{
    private readonly HttpClient api;
    private readonly Entry username = new() { Placeholder = "Usuario" };
    private readonly Entry password = new() { Placeholder = "Contraseña", IsPassword = true };
    private readonly Label status = new() { TextColor = Colors.Firebrick };
    public LoginPage(HttpClient http)
    {
        api = http; Title = "Acceso";
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 28, Spacing = 14, VerticalOptions = LayoutOptions.Center,
            Children = { new Label { Text = "GAMEVAULT", FontSize = 28, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = Color.FromArgb("#24365B") },
                new Label { Text = "Gestor de videojuegos y ventas", HorizontalOptions = LayoutOptions.Center }, username, password,
                new Button { Text = "Iniciar sesión", Command = new Command(async () => await Login()) },
                new Button { Text = "Crear cuenta", BackgroundColor = Colors.LightGray, TextColor = Colors.Black, Command = new Command(async () => await Register()) }, status } } };
    }
    private async Task Login()
    {
        try
        {
            status.Text = ""; var response = await api.PostAsJsonAsync("/api/auth/login", new { Username = username.Text, Password = password.Text });
            if (!response.IsSuccessStatusCode) { status.Text = await response.Content.ReadAsStringAsync(); return; }
            var auth = await response.Content.ReadFromJsonAsync<AuthDto>();
            api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
            Application.Current!.MainPage = new GameVaultFlyoutPage(api);
        }
        catch (Exception ex) { status.Text = ex.Message; }
    }
    private async Task Register()
    {
        try { var response = await api.PostAsJsonAsync("/api/auth/register", new { Username = username.Text, Password = password.Text }); status.Text = await response.Content.ReadAsStringAsync(); }
        catch (Exception ex) { status.Text = ex.Message; }
    }
    private record AuthDto(string Token, DateTime ExpiresAt, string Username);
}
