using BackendController.Options;
using Microsoft.Extensions.Options;
namespace BackendController.Services;

/// <summary>
/// Resuelve implementaciones registradas por clave. Los controladores dependen de
/// IPersistenceResolver y de los contratos de repositorio, nunca de clases concretas.
/// </summary>
public class PersistenceResolver(IServiceProvider services, IOptions<PersistenceOptions> options) : IPersistenceResolver
{
    public string ActiveMode => Normalize(options.Value.Mode);

    public T Resolve<T>(string? target = null) where T : class
    {
        var requested = string.IsNullOrWhiteSpace(target) ||
                        target.Equals("active", StringComparison.OrdinalIgnoreCase)
            ? ActiveMode
            : Normalize(target);

        // No se enumeran aquí las tecnologías disponibles. Basta con registrar una nueva
        // implementación por clave en DI; el resolver no necesita modificarse (Open/Closed).
        return services.GetKeyedService<T>(requested)
            ?? throw new ArgumentException($"No hay una implementación de {typeof(T).Name} registrada para '{requested}'.");
    }

    private static string Normalize(string value) =>
        value.Trim().Equals("DataSet", StringComparison.OrdinalIgnoreCase)
            || value.Trim().Equals("memory", StringComparison.OrdinalIgnoreCase)
            ? "dataset"
            : value.Trim().ToLowerInvariant();
}
