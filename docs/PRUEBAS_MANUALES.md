# Plan de pruebas manuales — GameVault

| ID | Área | Prueba | Resultado esperado |
|---|---|---|---|
| T01 | Inicio | Arrancar API en modo DataSet | API disponible en `http://localhost:5080`; Swagger operativo. |
| T02 | MCP | Arrancar MCP Server | MCP disponible en `http://localhost:5090/mcp`. |
| T03 | Registro | Registrar usuario con contraseña de 8+ caracteres | HTTP 200; usuario creado. |
| T04 | Login/JWT | Login con credenciales correctas | HTTP 200; token y expiración devueltos. |
| T05 | Seguridad | Llamar `GET /api/games` sin token | HTTP 401. |
| T06 | CRUD | Crear, listar, editar y borrar un videojuego | 201/204; cambios visibles en el repositorio seleccionado. |
| T07 | DataSet | `Persistence:Mode=DataSet`; consultar `source=memory` | Juegos iniciales y registros de memoria visibles; los datos en memoria se reinician al parar API. |
| T08 | MySQL | `Persistence:Mode=MySql`; iniciar API | Migración aplicada; tablas `Games` y `Users`; CRUD persistente tras reinicio. |
| T09 | Importación Kaggle | Ejecutar `scripts/descargar-kaggle.ps1`/`.sh` y luego importar `vgsales.csv` a memoria y MySQL desde WPF | El script valida el dataset completo; mensaje con cantidad importada; selector permite consultar ambos destinos. |
| T10 | LINQ | Buscar/ordenar por ventas globales en repositorios | Registros ordenados de mayor a menor venta global. |
| T11 | MCP search | Preguntar por un juego/plataforma desde WPF | Respuesta con coincidencias del catálogo y ruta de reglas/MCP. |
| T12 | MCP stats | Preguntar cuántos registros hay | Devuelve total, número de plataformas/géneros y ventas acumuladas. |
| T13 | MCP tools | Consultar top de ventas y ventas por plataforma | Lista ordenada de videojuegos y agregados por plataforma. |
| T14 | LLM router | Configurar `Mcp:Router=LLM`, `Llm:BaseUrl`, `Llm:ApiKey`, `Llm:Model` y plantear pregunta abierta | Respuesta con contexto del catálogo y ruta `Enrutador LLM`. |
| T15 | Logging | Ejecutar peticiones HTTP | Logs con método, ruta, código de respuesta y duración. |
| T16 | MAUI | Ejecutar en emulador Android o target Windows | Login; catálogo; alta/edición; borrado; navegación a la pantalla MCP independiente y consulta natural. |
| T17 | Docker | `docker compose up --build` | MySQL, API y MCP arrancan; Swagger y endpoint de salud responden. |
| T18 | WPF MDI | Abrir Catálogo, Importación y Chatbot; mover, redimensionar, maximizar, minimizar, cerrar y reabrir las ventanas | Las ventanas internas son independientes y siguen permitiendo sus operaciones. |
| T19 | Open/Closed | Cambiar `Persistence:Mode` a `DataSet` y después `MySql`; probar `source=memory` y `source=mysql` | `PersistenceResolver` selecciona las implementaciones registradas por clave; `GamesController` solo depende de `IGameRepository`. |
| T20 | Descarga Kaggle | Ejecutar el script oficial con credenciales personales | Se crea `data/vgsales.csv` y se validan sus columnas y un volumen de registros superior a 10.000. |
