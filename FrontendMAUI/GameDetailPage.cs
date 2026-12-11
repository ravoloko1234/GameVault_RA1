using System.Globalization;
using System.Net.Http.Json;
namespace FrontendMAUI;
public class GameDetailPage : ContentPage
{
    private readonly HttpClient api; private readonly GamesPage.GameDto? original; private readonly Func<Task> onSaved;
    private readonly Entry name = new() { Placeholder = "Nombre del videojuego *" };
    private readonly Entry platform = new() { Placeholder = "Plataforma (PC, PS4, Wii...)" };
    private readonly Entry genre = new() { Placeholder = "Género" };
    private readonly Entry publisher = new() { Placeholder = "Distribuidora" };
    private readonly Entry year = new() { Placeholder = "Año", Keyboard = Keyboard.Numeric };
    private readonly Entry na = new() { Placeholder = "Ventas Norteamérica (millones)", Keyboard = Keyboard.Numeric };
    private readonly Entry eu = new() { Placeholder = "Ventas Europa (millones)", Keyboard = Keyboard.Numeric };
    private readonly Entry jp = new() { Placeholder = "Ventas Japón (millones)", Keyboard = Keyboard.Numeric };
    private readonly Entry other = new() { Placeholder = "Ventas otras regiones (millones)", Keyboard = Keyboard.Numeric };
    private readonly Entry global = new() { Placeholder = "Ventas globales (millones)", Keyboard = Keyboard.Numeric };
    private readonly Label status = new() { TextColor = Colors.Firebrick };
    public GameDetailPage(HttpClient http, GamesPage.GameDto? game, Func<Task> refresh)
    {
        api = http; original = game; onSaved = refresh; Title = game is null ? "Nuevo videojuego" : "Editar videojuego";
        if (game is not null)
        {
            name.Text = game.Name; platform.Text = game.Platform; genre.Text = game.Genre; publisher.Text = game.Publisher; year.Text = game.Year?.ToString();
            na.Text = F(game.NorthAmericaSales); eu.Text = F(game.EuropeSales); jp.Text = F(game.JapanSales); other.Text = F(game.OtherSales); global.Text = F(game.GlobalSales);
        }
        var save = new Button { Text = "Guardar" }; save.Clicked += async (_, _) => await Save();
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 20, Spacing = 12, Children = {
            new Label { Text = Title.ToUpperInvariant(), FontSize = 21, FontAttributes = FontAttributes.Bold },
            name, platform, genre, publisher, year, na, eu, jp, other, global, save, status } } };
    }
    private static string F(double value) => value.ToString(CultureInfo.InvariantCulture);
    private static double N(string? value) => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : 0;
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(name.Text)) { status.Text = "El nombre del videojuego es obligatorio."; return; }
        try
        {
            var payload = new { Id = original?.Id ?? 0, Name = name.Text.Trim(), Platform = platform.Text ?? "", Genre = genre.Text ?? "", Publisher = publisher.Text ?? "",
                Year = int.TryParse(year.Text, out var y) ? y : (int?)null, NorthAmericaSales = N(na.Text), EuropeSales = N(eu.Text), JapanSales = N(jp.Text), OtherSales = N(other.Text), GlobalSales = N(global.Text) };
            var response = original is null ? await api.PostAsJsonAsync("/api/games", payload) : await api.PutAsJsonAsync($"/api/games/{original.Id}", payload);
            if (!response.IsSuccessStatusCode) { status.Text = await response.Content.ReadAsStringAsync(); return; }
            await onSaved(); await Navigation.PopAsync();
        }
        catch (Exception ex) { status.Text = ex.Message; }
    }
}
