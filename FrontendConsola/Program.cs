using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Modelo.Contracts;
using Modelo.Entidades;
var http = new HttpClient { BaseAddress = new Uri("http://localhost:5080") };
Console.WriteLine("=== GAMEVAULT · GESTOR DE VIDEOJUEGOS ===");
while (true)
{
    Console.WriteLine("\n1 Registrar  2 Login  3 Listar  4 Crear  5 Editar  6 Eliminar  7 Importar CSV  8 Consulta MCP  0 Salir");
    Console.Write("Opción: "); var op = Console.ReadLine();
    try
    {
        if (op == "0") break;
        if (op == "1")
        {
            var r = await http.PostAsJsonAsync("/api/auth/register", new RegisterRequest(Read("Usuario: "), ReadPassword("Contraseña (mínimo 8 caracteres): ")));
            Console.WriteLine(await r.Content.ReadAsStringAsync()); continue;
        }
        if (op == "2")
        {
            var r = await http.PostAsJsonAsync("/api/auth/login", new LoginRequest(Read("Usuario: "), ReadPassword("Contraseña: ")));
            if (!r.IsSuccessStatusCode) { Console.WriteLine(await r.Content.ReadAsStringAsync()); continue; }
            var auth = await r.Content.ReadFromJsonAsync<AuthResponse>();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);
            Console.WriteLine($"Sesión iniciada. Caduca: {auth.ExpiresAt.ToLocalTime()}"); continue;
        }
        if (http.DefaultRequestHeaders.Authorization is null) { Console.WriteLine("Inicia sesión primero."); continue; }
        switch (op)
        {
            case "3":
                var games = await http.GetFromJsonAsync<List<Game>>("/api/games") ?? [];
                foreach (var g in games) Console.WriteLine($"{g.Id,4} | {g.Name} | {g.Platform} | {g.Genre} | {g.Year} | {g.GlobalSales:F2} M");
                break;
            case "4":
            case "5":
                var id = op == "5" ? ReadInt("ID: ") : 0;
                var game = ReadGame(id);
                var save = id == 0 ? await http.PostAsJsonAsync("/api/games", game) : await http.PutAsJsonAsync($"/api/games/{id}", game);
                Console.WriteLine(save.IsSuccessStatusCode ? "Videojuego guardado." : await save.Content.ReadAsStringAsync());
                break;
            case "6":
                var deleteId = ReadInt("ID: "); var del = await http.DeleteAsync($"/api/games/{deleteId}");
                Console.WriteLine(del.IsSuccessStatusCode ? "Videojuego eliminado." : await del.Content.ReadAsStringAsync()); break;
            case "7":
                var path = Read("Ruta de vgsales.csv: "); await using (var fs = File.OpenRead(path)) using (var form = new MultipartFormDataContent())
                { form.Add(new StreamContent(fs), "file", Path.GetFileName(path)); var imp = await http.PostAsync("/api/games/import", form); Console.WriteLine(await imp.Content.ReadAsStringAsync()); }
                break;
            case "8":
                var response = await http.PostAsJsonAsync("/api/games/ask", new NaturalQueryRequest(Read("Pregunta sobre videojuegos: ")));
                var answer = await response.Content.ReadFromJsonAsync<NaturalQueryResponse>();
                Console.WriteLine(answer is null ? await response.Content.ReadAsStringAsync() : $"{answer.Answer}\n[Enrutamiento: {answer.Route}]"); break;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }
    catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
}
static string Read(string label) { Console.Write(label); return Console.ReadLine() ?? ""; }
static int ReadInt(string label) => int.TryParse(Read(label), out var x) ? x : 0;
static double ReadDouble(string label) => double.TryParse(Read(label), NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? x : 0;
static Game ReadGame(int id) => new() { Id=id, Name=Read("Nombre: "), Platform=Read("Plataforma: "), Genre=Read("Género: "), Publisher=Read("Distribuidora: "), Year=int.TryParse(Read("Año: "), out var y) ? y : null,
    NorthAmericaSales=ReadDouble("Ventas Norteamérica (M): "), EuropeSales=ReadDouble("Ventas Europa (M): "), JapanSales=ReadDouble("Ventas Japón (M): "), OtherSales=ReadDouble("Ventas otras regiones (M): "), GlobalSales=ReadDouble("Ventas globales (M): ") };
static string ReadPassword(string label) { Console.Write(label); var b = new StringBuilder(); ConsoleKeyInfo k; while ((k=Console.ReadKey(true)).Key!=ConsoleKey.Enter) { if(k.Key==ConsoleKey.Backspace&&b.Length>0)b.Length--; else if(!char.IsControl(k.KeyChar))b.Append(k.KeyChar); } Console.WriteLine(); return b.ToString(); }
