using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Modelo.Contracts;
using Modelo.Entidades;
namespace FrontendWPF;
public static class ApiClient
{
    public static HttpClient Http { get; } = new() { BaseAddress = new Uri("http://localhost:5080") };
    public static async Task<bool> Login(string user, string pass)
    {
        var response = await Http.PostAsJsonAsync("/api/auth/login", new LoginRequest(user, pass));
        if (!response.IsSuccessStatusCode) return false;
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
        return true;
    }
    public static async Task<string> Register(string user, string pass)
    {
        var response = await Http.PostAsJsonAsync("/api/auth/register", new RegisterRequest(user, pass));
        return await response.Content.ReadAsStringAsync();
    }
    public static Task<List<Game>?> Games(string source = "active") =>
        Http.GetFromJsonAsync<List<Game>>($"/api/games?source={Uri.EscapeDataString(source)}");
}
