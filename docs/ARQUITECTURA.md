# Justificación de arquitectura — GameVault

## Separación por capas

Los tres clientes consumen una única API REST. No acceden directamente a MySQL ni al DataSet. El backend concentra la autenticación, las validaciones, el acceso a datos, la importación y el servicio de consultas MCP/LLM.

## Principio Open/Closed

`IGameRepository` define el contrato de acceso a videojuegos y `IUserRepository` define el acceso a usuarios. `DataSetGameRepository`/`DataSetUserRepository` y `EfGameRepository`/`EfUserRepository` implementan esos contratos. La API registra ambas implementaciones con claves de DI (`dataset` y `mysql`). `PersistenceResolver` traduce `active` según `Persistence:Mode` y `memory` al alias `dataset`. `GamesController` y `AuthController` utilizan `PersistenceResolver` para resolver únicamente los contratos `IGameRepository` e `IUserRepository`; no seleccionan tipos concretos ni contienen un `switch` de implementaciones. Añadir otra persistencia requiere registrar una nueva implementación y su clave, no reescribir las operaciones CRUD.

## Persistencia y LINQ

- **DataSet:** tabla `Games` en memoria; se mapea a entidades `Game` y se ordena/consulta con LINQ.
- **MySQL:** `GameVaultDbContext`, Entity Framework Core Code First, migración `InitialCreate` y operaciones LINQ asíncronas.

El dataset de referencia almacena ventas regionales/globales en millones de unidades. El identificador de base de datos de GameVault es propio; no depende del `Rank` del dataset.

## API y seguridad JWT

El usuario se registra. La contraseña se deriva con PBKDF2 y sal aleatoria; no se guarda en texto plano. El endpoint de login crea un JWT con emisor, audiencia, rol y expiración. Las rutas `/api/games` exigen Bearer JWT. El servidor MCP usa una clave interna distinta (`X-Internal-Api-Key`) para acceder al endpoint interno de catálogo.

## MCP y enrutamiento

1. `NaturalLanguageRouter` evalúa primero expresiones conocidas sobre videojuegos, plataformas, ventas y estadísticas.
2. Las preguntas que encajan usan `McpClient`.
3. `McpClient` ejecuta la inicialización MCP y llama a herramientas del MCP Server.
4. Si no encaja en reglas y `Mcp:Router` está en `LLM`, el modelo selecciona una herramienta MCP permitida. `McpClient` ejecuta la herramienta seleccionada; el acceso a datos se mantiene en MCP. Si no hay credenciales, se utiliza la ruta MCP de respaldo.

El servidor MCP publica herramientas de búsqueda, estadísticas, top de ventas y ventas por plataforma, además de un recurso y un prompt.

## Clientes y experiencia

- **Consola:** registro, login, CRUD, CSV y consultas MCP mediante menú.
- **WPF:** contiene un escritorio MDI real dentro de la ventana principal. Un `Canvas` aloja tres ventanas internas independientes (Master/Detail, Configuración/Importación y Chatbot MCP). Cada ventana se puede mover con su barra de título, redimensionar con el tirador inferior, maximizar/restaurar, minimizar u ocultar y volver a abrir desde la barra inferior. Las operaciones de negocio siguen siendo controles WPF y consumen la API REST.
- **MAUI:** navegación, login/registro, listado diferido (Lazy Loading), detalle para alta/edición, borrado y una página MCP independiente.

## Extras

`RequestLoggingMiddleware` registra método HTTP, ruta, estado y duración. Docker Compose despliega MySQL, API y MCP como contenedores independientes.
