using Microsoft.Extensions.Logging;
namespace FrontendMAUI;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder(); builder.UseMauiApp<App>();
#if ANDROID
        var apiUrl = "http://10.0.2.2:5080";
#elif WINDOWS
        var apiUrl = "http://localhost:5080";
#else
        var apiUrl = "http://192.168.1.100:5080"; // Sustituye por la IP LAN del PC que ejecuta la API.
#endif
        builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(apiUrl) });
        return builder.Build();
    }
}
