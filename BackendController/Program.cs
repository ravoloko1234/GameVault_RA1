using System.Text;
using BackendController.Options;
using BackendController.Services;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Repositorio.Interfaces;
using Repositorio.RepositorioDataSet;
using Repositorio.RepositorioEF;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls(builder.Configuration["ASPNETCORE_URLS"] ?? "http://0.0.0.0:5080");
builder.Services.AddOptions<PersistenceOptions>().Bind(builder.Configuration.GetSection("Persistence"))
    .Validate(o => o.Mode.Equals("DataSet", StringComparison.OrdinalIgnoreCase) || o.Mode.Equals("MySql", StringComparison.OrdinalIgnoreCase), "Persistence:Mode debe ser DataSet o MySql.").ValidateOnStart();
builder.Services.AddOptions<JwtOptions>().Bind(builder.Configuration.GetSection("Jwt"))
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Issuer y Jwt:Audience son obligatorios.")
    .Validate(o => Encoding.UTF8.GetByteCount(o.Key ?? "") >= 32, "Jwt:Key debe tener al menos 32 bytes.")
    .Validate(o => o.Minutes > 0, "Jwt:Minutes debe ser mayor que cero.").ValidateOnStart();
builder.Services.AddOptions<McpOptions>().Bind(builder.Configuration.GetSection("Mcp"))
    .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "Mcp:BaseUrl debe ser una URL absoluta.")
    .Validate(o => o.Router.Equals("Rules", StringComparison.OrdinalIgnoreCase) || o.Router.Equals("LLM", StringComparison.OrdinalIgnoreCase), "Mcp:Router debe ser Rules o LLM.")
    .Validate(o => !string.IsNullOrWhiteSpace(o.ApiKey), "Mcp:ApiKey es obligatoria para el acceso interno de MCP.")
    .ValidateOnStart();
builder.Services.AddOptions<LlmOptions>().Bind(builder.Configuration.GetSection("Llm"));
builder.Services.AddHealthChecks();
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
        ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
    };
});
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "GameVault API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Description = "Introduce el token JWT con esquema Bearer.", Name = "Authorization", In = ParameterLocation.Header, Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
});
var connectionString = builder.Configuration.GetConnectionString("MySql")!;
builder.Services.AddDbContext<GameVaultDbContext>(options => options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)), mysql => mysql.MigrationsAssembly(typeof(GameVaultDbContext).Assembly.FullName)));
builder.Services.AddSingleton<DataSetGameRepository>();
builder.Services.AddScoped<EfGameRepository>();
builder.Services.AddSingleton<DataSetUserRepository>();
builder.Services.AddScoped<EfUserRepository>();

// Implementations registered by key: adding a repository does not require changing controllers.
builder.Services.AddKeyedSingleton<IGameRepository>("dataset", (sp, _) => sp.GetRequiredService<DataSetGameRepository>());
builder.Services.AddKeyedScoped<IGameRepository>("mysql", (sp, _) => sp.GetRequiredService<EfGameRepository>());
builder.Services.AddKeyedSingleton<IUserRepository>("dataset", (sp, _) => sp.GetRequiredService<DataSetUserRepository>());
builder.Services.AddKeyedScoped<IUserRepository>("mysql", (sp, _) => sp.GetRequiredService<EfUserRepository>());
builder.Services.AddScoped<IPersistenceResolver, PersistenceResolver>();
// Default IGameRepository is resolved from the mode in appsettings.json.
builder.Services.AddScoped<IGameRepository>(sp =>
    sp.GetRequiredService<IPersistenceResolver>().Resolve<IGameRepository>());

var mode = builder.Configuration["Persistence:Mode"] ?? "DataSet";
builder.Services.AddSingleton<CsvGameImporter>();
builder.Services.AddHttpClient<McpClient>(client => client.BaseAddress = new Uri(builder.Configuration["Mcp:BaseUrl"] ?? "http://localhost:5090"));
builder.Services.AddHttpClient<NaturalLanguageRouter>();
var app = builder.Build();
if (mode.Equals("MySql", StringComparison.OrdinalIgnoreCase))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<GameVaultDbContext>();
    await db.Database.MigrateAsync();
}
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseSwagger(); app.UseSwaggerUI();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers(); app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Ok(new { application = "GameVault API", mode, docs = "/swagger" }));
app.Run();
