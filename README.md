# GameVault — Proyecto final RA1

Aplicación .NET 10 para gestionar un catálogo de videojuegos y analizar sus ventas por plataforma, género, distribuidora y región. La solución incorpora API REST, JWT, dos mecanismos de persistencia, importación CSV desde la aplicación, cliente MCP, enrutamiento por reglas/LLM y clientes consola, WPF y .NET MAUI.

> **Importante sobre el estado:** el código ha sido adaptado a la temática de videojuegos y revisado estáticamente. En este entorno no está instalado el SDK de .NET ni Docker, por lo que no se ha podido ejecutar una compilación real ni probar la aplicación contra MySQL. Debe compilarse y probarse en Visual Studio antes de la entrega.

## 1. Requisitos

- .NET 10 SDK y Visual Studio 2026.
- Workloads de ASP.NET y desarrollo web, Desarrollo de escritorio .NET y .NET MAUI (para el proyecto MAUI).
- MySQL 8 para persistencia relacional.
- Docker Desktop para probar el despliegue opcional.
- API compatible con OpenAI y clave de API para demostrar el enrutador LLM (opcional).

## 2. Arquitectura de la solución

| Proyecto | Responsabilidad |
|---|---|
| `Modelo` | Entidad `Game`, usuario y contratos HTTP. |
| `Repositorio` | `IGameRepository`, implementación DataSet y EF Core/MySQL Code First. |
| `BackendController` | API REST, autenticación JWT, importación CSV, opciones y enrutamiento IA. |
| `FrontendConsola` | Login/registro, CRUD, importación CSV y consultas MCP. |
| `FrontendWPF` | Login/registro, espacio de trabajo Master/Detail, importación a memoria/MySQL y chatbot. |
| `FrontendMAUI` | Login/registro, listado, alta, edición, borrado y pantalla MCP independiente con navegación. |
| `MCPServer` | Servidor MCP con herramientas, recursos y prompts de videojuegos. |

## 3. Arranque local (modo DataSet)

1. Abre `MiSolucion.sln` en Visual Studio 2026.
2. En `BackendController/appsettings.json`, deja `Persistence:Mode` en `DataSet`.
3. Configura varios proyectos de inicio: `BackendController` y `MCPServer`. La API usa `http://localhost:5080`; MCP usa `http://localhost:5090`.
4. Abre Swagger: `http://localhost:5080/swagger`.
5. Para descargar el CSV completo de Kaggle, configura tus credenciales y ejecuta `powershell -ExecutionPolicy Bypass -File .\scripts\descargar-kaggle.ps1`. El script deja `data/vgsales.csv` y comprueba encabezados y número de filas. Puedes probar primero el CRUD sin descargarlo: el DataSet incluye cuatro juegos iniciales.
6. Registra un usuario con `POST /api/auth/register`, por ejemplo:
   ```json
   { "username": "alumno", "password": "Cambiar123!" }
   ```
7. Ejecuta `FrontendConsola` o `FrontendWPF`, inicia sesión y trabaja con el catálogo.
8. MAUI se puede arrancar sobre Android Emulator (`10.0.2.2`) o Windows. En un dispositivo físico modifica la URL API en `FrontendMAUI/MauiProgram.cs` por la IP LAN del PC.

En modo DataSet se incluyen cuatro juegos iniciales de demostración. La información del catálogo y los usuarios de memoria se pierde al reiniciar la API.

## 4. Persistencia

### DataSet (modo desconectado)

`Persistence:Mode = "DataSet"` selecciona `DataSetGameRepository`, que mantiene la tabla `Games` en un `DataSet`. La capa de repositorio realiza consultas/ordenaciones con LINQ y conserva el contrato `IGameRepository`.

### MySQL (modo conectado)

1. Crea la base de datos `gamevault_ra1` o permite que el usuario MySQL la cree.
2. Edita `ConnectionStrings:MySql` en `BackendController/appsettings.json` con tus credenciales locales.
3. Cambia `Persistence:Mode` a `MySql`.
4. Arranca la API: aplica las migraciones incluidas mediante `Database.MigrateAsync()`.
5. Registra el usuario de aplicación y prueba CRUD.

El proveedor EF Core utilizado es `Microting.EntityFrameworkCore.MySql` 10.0.14, compatible con EF Core 10; revisa NuGet si decides actualizar versiones. La migración `202612100001_InitialCreate` crea las tablas `Games` y `Users`.

### Elegir dónde leer/escribir

La API acepta `source`/`target`:
- `GET /api/games?source=active|memory|mysql`
- `GET /api/games/{id}?target=active|memory|mysql`
- `POST /api/games?target=active|memory|mysql`
- `PUT /api/games/{id}?target=active|memory|mysql`
- `DELETE /api/games/{id}?target=active|memory|mysql`
- `POST /api/games/import?target=active|memory|mysql`

`IPersistenceResolver`/`PersistenceResolver` convierten `active` en el modo elegido en `appsettings.json` y resuelven contratos (`IGameRepository`/`IUserRepository`) mediante claves de DI (`dataset` y `mysql`). `memory` es el alias de la GUI para DataSet. Para añadir otra persistencia se registra una implementación con una nueva clave en DI; el resolver y los controladores no necesitan conocer la clase concreta. En WPF, el selector del catálogo permite consultar cada repositorio y los botones de importación permiten importar el CSV específicamente a DataSet o MySQL. MySQL debe estar iniciado para acceder a `mysql`.

## 5. Dataset de Kaggle: Video Game Sales

Se utiliza el conjunto **Video Game Sales**, publicado en Kaggle: https://www.kaggle.com/datasets/gregorut/videogamesales. Su estructura incluye nombre del juego, plataforma, año, género, publisher y ventas regionales/globales. La ficha de un espejo de este dataset en Hugging Face muestra aproximadamente 16,6 mil filas y los once campos, y se identifica como espejo del dataset de Kaggle.

- `data/vgsales_sample.csv` incluye 40 filas para probar la importación rápidamente; **no sustituye la descarga completa**.
- Para descargar el fichero completo `vgsales.csv` desde Kaggle, ejecuta `scripts/descargar-kaggle.ps1` en Windows o `scripts/descargar-kaggle.sh` en Linux/macOS. Ambos usan Kaggle CLI y requieren credenciales personales. Después selecciónalo desde la opción de importación en consola/WPF.
- El importador admite los encabezados del dataset (`Name`, `Platform`, `Year`, `Genre`, `Publisher`, `NA_Sales`, `EU_Sales`, `JP_Sales`, `Other_Sales`, `Global_Sales`) y aliases equivalentes en español.
- Las columnas de ventas son millones de unidades; el campo `Rank` de Kaggle se ignora, porque la aplicación genera su propio `Id` interno.

Consulta `data/KAGGLE_DATASET.md` para la atribución, referencia del espejo y nota sobre licencias. La licencia declarada por el espejo no debe confundirse con los términos de cualquier descarga original de Kaggle.

## 6. MCP y enrutador de lenguaje natural

El cliente MCP del backend inicia el protocolo y llama al servidor `MCPServer` en `http://localhost:5090/mcp`. El servidor ofrece:
- `search_games`: busca por nombre, plataforma, género o distribuidora.
- `game_stats`: número de registros, plataformas, géneros y suma de ventas.
- `top_selling_games`: devuelve los videojuegos con mayor venta global.
- `platform_sales`: compara ventas globales agregadas por plataforma.

Además expone un recurso `gamevault://catalog/overview` y el prompt `consultar_videojuegos`.

`NaturalLanguageRouter` comprueba primero las reglas deterministas. Cuando la pregunta no coincide con ellas y `Mcp:Router` está en `LLM`, el LLM selecciona una de las herramientas MCP permitidas (`search_games`, `game_stats`, `top_selling_games` o `platform_sales`) y el cliente MCP ejecuta esa herramienta. Si no hay proveedor configurado, recurre al enrutamiento de reglas/MCP. La clave interna `Mcp:ApiKey` protege el endpoint de catálogo utilizado por MCP y es diferente del JWT de usuario.

Nunca publiques claves ni contraseñas en GitHub. Cambia `Mcp:ApiKey` en ambos `appsettings.json`; en Docker usa `.env`. El fichero `.env` y la carpeta de credenciales de Kaggle están excluidos por `.gitignore`.

## 7. Seguridad, logs y GUI

- Las rutas `/api/games` requieren JWT.
- Las contraseñas se derivan con PBKDF2 y sal aleatoria.
- MCP usa la cabecera interna `X-Internal-Api-Key` para obtener los datos del backend.
- `RequestLoggingMiddleware` registra método, ruta, código HTTP y duración.
- WPF incorpora un escritorio MDI propio: un `Canvas` aloja ventanas internas independientes de Master/Detail, importación/configuración y chatbot. Se pueden mover, redimensionar, maximizar, minimizar, ocultar y volver a abrir desde la barra inferior.
- MAUI incluye un Flyout de navegación entre catálogo y pantalla MCP; desde el catálogo se abre una página Detail independiente para altas y ediciones. El listado se carga al mostrar la pantalla por primera vez (Lazy Loading).

## 8. Docker (extra)

Desde la carpeta raíz, copia `.env.example` a `.env` y sustituye los secretos. Para activar la ruta LLM rellena `LLM_BASE_URL` y `LLM_API_KEY`. Después ejecuta:
```powershell
docker compose up --build
```

Se levantan MySQL, API y MCP. Swagger queda en `http://localhost:5080/swagger`, la salud de la API en `http://localhost:5080/health` y MCP en `http://localhost:5090`. Las contraseñas del Compose son solo de desarrollo: sustitúyelas antes de cualquier despliegue.

## 9. Pruebas y entrega

1. Descarga y valida el dataset completo con `scripts/descargar-kaggle.ps1` o `scripts/descargar-kaggle.sh`.
2. Ejecuta `scripts/validar-solucion.ps1` en Windows con los workloads .NET instalados.
3. Ejecuta todos los casos de `docs/PRUEBAS_MANUALES.md`.
4. Demuestra la importación del CSV completo en ambos sistemas de persistencia.
5. Prueba las herramientas MCP y el enrutador LLM con una clave propia.
6. Añade capturas reales de todas las interfaces a GitHub.
7. El enunciado original pide un vídeo de explicación del código (máximo 10 min), un vídeo de funcionamiento (5 min) y la transcripción TXT de ambos. Consulta `docs/GUIA_DEFENSA.md`.
