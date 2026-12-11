# Guía para la defensa — GameVault

El enunciado pide un vídeo de explicación del código de hasta 10 minutos, un vídeo de funcionamiento de 5 minutos y la transcripción TXT de ambos. Esta guía propone un orden para enseñar el proyecto.

## Vídeo de explicación del código (máximo 10 minutos)
1. **Arquitectura (1 min):** mostrar `MiSolucion.sln` y explicar Modelo, Repositorio, API, tres clientes y MCP.
2. **API y JWT (1,5 min):** enseñar `AuthController`, `GamesController`, `InternalCatalogController` y `Program.cs`. Explicar el token Bearer, caducidad y clave interna de MCP.
3. **Persistencia (2 min):** abrir `IGameRepository`, `DataSetGameRepository`, `EfGameRepository`, `PersistenceResolver`, `GameVaultDbContext` y la migración inicial. Explicar los servicios registrados por clave, `Persistence:Mode`, LINQ y Open/Closed.
4. **Dataset (1 min):** enseñar `CsvGameImporter`, los campos `Name`, `Platform`, `Genre`, `Publisher`, `Year`, ventas por región y la opción de importar a ambos destinos. Aclarar que el CSV incluido es una muestra y mostrar el fichero completo descargado de Kaggle en la entrega.
5. **MCP / IA (2 min):** enseñar `McpClient`, `NaturalLanguageRouter`, `GameTools`, `GameResources` y `GamePrompts`. Explicar prioridad de reglas y ruta LLM.
6. **Clientes (1,5 min):** mostrar consola; en WPF, abrir las tres ventanas MDI, moverlas, redimensionarlas, maximizarlas y minimizarlas; y mostrar MAUI: login, catálogo, detalle y pantalla MCP independiente. Señalar `async`/`await` y Lazy Loading.
7. **Extras (1 min):** Docker Compose, `RequestLoggingMiddleware` y endpoint `/health`.

## Vídeo de funcionamiento (5 minutos)
1. Iniciar API y MCP; mostrar Swagger y `/health`.
2. Registrar un usuario e iniciar sesión.
3. Crear, editar, listar y borrar un videojuego.
4. Ejecutar previamente `scripts/descargar-kaggle.ps1`, y después importar `vgsales.csv` completo desde Kaggle a DataSet y MySQL; cambiar el selector de WPF para consultar cada origen.
5. Preguntar por los juegos más vendidos, ventas por plataforma y estadísticas desde MCP.
6. Hacer una pregunta abierta no incluida en reglas con LLM configurado y enseñar la ruta LLM.

## Capturas necesarias
- Login.
- Escritorio WPF MDI con dos o más ventanas internas abiertas.
- Ventana Master/Detail con juegos y plataformas.
- Ventana de configuración e importación CSV.
- Ventana de chatbot MCP.
- Consola mostrando CRUD.
- MAUI: acceso, catálogo, detalle y pantalla MCP independiente.
- Swagger autorizado con JWT.
- Docker Compose con API, MCP y MySQL activos.

No grabes el vídeo definitivo hasta que las operaciones que aparecen en la demostración se hayan probado en tu equipo.
