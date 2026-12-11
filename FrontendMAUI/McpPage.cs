using System.Net.Http.Json;
namespace FrontendMAUI;

/// <summary>Pantalla independiente para consultas en lenguaje natural mediante MCP.</summary>
public class McpPage : ContentPage
{
    private readonly HttpClient api;
    private readonly Entry prompt = new() { Placeholder = "Ej.: ¿Qué plataforma acumula más ventas?", ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
    private readonly Button send = new() { Text = "Enviar consulta" };
    private readonly ActivityIndicator loading = new() { IsVisible = false, IsRunning = false };
    private readonly Label route = new() { TextColor = Colors.Gray, FontSize = 12 };
    private readonly Editor answer = new() { IsReadOnly = true, AutoSize = EditorAutoSizeOption.TextChanges, MinimumHeightRequest = 180, BackgroundColor = Color.FromArgb("#F4F6FA") };
    private readonly Label status = new() { TextColor = Colors.Firebrick };

    public McpPage(HttpClient client)
    {
        api = client;
        Title = "Asistente MCP";
        send.Clicked += async (_, _) => await AskAsync();
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 14,
                Children =
                {
                    new Label { Text = "GAMEVAULT · ASISTENTE MCP", FontSize = 21, FontAttributes = FontAttributes.Bold },
                    new Label { Text = "Formula preguntas en lenguaje natural sobre videojuegos, plataformas, géneros y ventas. El backend enruta primero mediante reglas y, si no hay coincidencia, puede utilizar el LLM configurado.", LineBreakMode = LineBreakMode.WordWrap },
                    prompt,
                    send,
                    loading,
                    status,
                    new Label { Text = "RESPUESTA", FontAttributes = FontAttributes.Bold, Margin = new Thickness(0, 10, 0, 0) },
                    route,
                    answer
                }
            }
        };
    }

    private async Task AskAsync()
    {
        if (string.IsNullOrWhiteSpace(prompt.Text))
        {
            status.Text = "Escribe una pregunta antes de enviarla.";
            return;
        }

        try
        {
            send.IsEnabled = false;
            loading.IsVisible = loading.IsRunning = true;
            status.Text = "";
            route.Text = "Consultando...";
            answer.Text = "";

            var response = await api.PostAsJsonAsync("/api/games/ask", new { Prompt = prompt.Text.Trim() });
            if (!response.IsSuccessStatusCode)
            {
                status.Text = await response.Content.ReadAsStringAsync();
                route.Text = "";
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<AskResponse>();
            answer.Text = result?.Answer ?? "El servidor no devolvió una respuesta.";
            route.Text = result is null ? "" : "Enrutamiento: " + result.Route;
        }
        catch (Exception ex)
        {
            status.Text = "No se pudo completar la consulta: " + ex.Message;
            route.Text = "";
        }
        finally
        {
            loading.IsVisible = loading.IsRunning = false;
            send.IsEnabled = true;
        }
    }

    private record AskResponse(string Answer, string Route);
}
