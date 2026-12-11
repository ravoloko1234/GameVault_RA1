namespace BackendController.Services;

/// <summary>Abstracción para seleccionar un repositorio registrado por clave.</summary>
public interface IPersistenceResolver
{
    string ActiveMode { get; }
    T Resolve<T>(string? target = null) where T : class;
}
