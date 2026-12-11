# Estado de entrega RA1 — GameVault

## Implementado en el código fuente

- API REST ASP.NET Core con autenticación JWT y CRUD de videojuegos.
- Persistencia DataSet en memoria y EF Core Code First para MySQL.
- Migración inicial y consultas LINQ en repositorios.
- Selección de repositorio mediante `IPersistenceResolver` y registro por clave en DI.
- Importador CSV para las columnas del dataset Video Game Sales.
- Interfaz WPF con escritorio MDI de ventanas internas: catálogo Master/Detail, importación/configuración y MCP.
- Cliente de consola con autenticación, CRUD, importación y consultas MCP.
- Cliente MAUI con login, listado, alta, edición, borrado y pantalla MCP independiente; carga diferida del catálogo.
- Cliente y servidor MCP, herramientas, recursos, prompts, enrutador por reglas y ruta LLM configurada.
- Docker Compose para MySQL, API y MCP; middleware de logging.
- Scripts de descarga de Kaggle, validación local y documentación de pruebas.

## Acciones externas que debe completar el alumno

1. Instalar .NET 10 SDK y los workloads de Visual Studio requeridos; ejecutar `scripts/validar-solucion.ps1`. Este entorno no dispone del SDK, por lo que la compilación real no se ha podido certificar aquí.
2. Configurar credenciales personales de Kaggle y ejecutar `scripts/descargar-kaggle.ps1` (Windows) o `.sh` (Linux/macOS). El ZIP contiene un CSV de muestra, no el conjunto completo; el fichero descargado debe quedar en `data/vgsales.csv`.
3. Configurar una clave válida de un proveedor compatible con OpenAI para demostrar la ruta LLM. Con las claves vacías, el backend utiliza la ruta MCP de respaldo.
4. Configurar y probar MySQL; ejecutar los casos de `docs/PRUEBAS_MANUALES.md`.
5. Abrir la solución, compilar y probar las tres interfaces (incluido MAUI en emulador/dispositivo), Docker y ambas rutas MCP.
6. Crear el repositorio GitHub público, añadir capturas reales de todas las pantallas, grabar los dos vídeos que pide el enunciado y adjuntar sus transcripciones TXT.

## Estado de verificación

Se han realizado comprobaciones estáticas de archivos de configuración, referencias de proyecto, XAML/event handlers, CSV de muestra y estructura Docker Compose. No se afirma que la solución compile o funcione en ejecución hasta completar las pruebas locales indicadas.
