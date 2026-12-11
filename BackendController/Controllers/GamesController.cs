
using BackendController.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modelo.Contracts;
using Modelo.Entidades;
using Repositorio.Interfaces;

namespace BackendController.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class GamesController(
    IPersistenceResolver persistenceResolver,
    CsvGameImporter importer,
    NaturalLanguageRouter router) : ControllerBase
{
    private IGameRepository Repository(string? target = null) =>
        persistenceResolver.Resolve<IGameRepository>(target);

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string source = "active",
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        try
        {
            var games = await Repository(source).GetAllAsync(ct);

            // Filtrar por nombre, plataforma, género o distribuidora.
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                games = games
                    .Where(g =>
                        (g.Name ?? "").Contains(
                            term, StringComparison.OrdinalIgnoreCase) ||
                        (g.Platform ?? "").Contains(
                            term, StringComparison.OrdinalIgnoreCase) ||
                        (g.Genre ?? "").Contains(
                            term, StringComparison.OrdinalIgnoreCase) ||
                        (g.Publisher ?? "").Contains(
                            term, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Sin paginación, devolver todos los resultados filtrados.
            if (page is null && pageSize is null)
                return Ok(games);

            int currentPage = Math.Max(1, page ?? 1);
            int size = Math.Clamp(pageSize ?? 50, 1, 200);

            var result = games
                .Skip((currentPage - 1) * size)
                .Take(size)
                .ToList();

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(
        int id,
        [FromQuery] string target = "active",
        CancellationToken ct = default)
    {
        try
        {
            var game = await Repository(target).GetByIdAsync(id, ct);
            return game is null ? NotFound() : Ok(game);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post(
        Game game,
        [FromQuery] string target = "active",
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(game.Name))
            return BadRequest("El nombre del videojuego es obligatorio.");

        try
        {
            game.Id = 0;
            var created = await Repository(target).AddAsync(game, ct);
            return CreatedAtAction(
                nameof(Get),
                new { id = created.Id, target },
                created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        Game game,
        [FromQuery] string target = "active",
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(game.Name))
            return BadRequest("El nombre del videojuego es obligatorio.");

        try
        {
            game.Id = id;
            return await Repository(target).UpdateAsync(game, ct)
                ? NoContent()
                : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        [FromQuery] string target = "active",
        CancellationToken ct = default)
    {
        try
        {
            return await Repository(target).DeleteAsync(id, ct)
                ? NoContent()
                : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("import")]
    [RequestSizeLimit(25_000_000)]
    public async Task<IActionResult> Import(
        IFormFile file,
        [FromQuery] string target = "active",
        CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Selecciona un fichero CSV.");

        try
        {
            await using var stream = file.OpenReadStream();
            var games = await importer.ParseAsync(stream, ct);
            var count = await Repository(target).ImportAsync(games, ct);

            return Ok(new GameImportResult(
                count,
                $"Se han importado {count} videojuegos en {target}."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask(
        NaturalQueryRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Prompt))
            return BadRequest("Escribe una pregunta.");

        var (answer, route) = await router.AskAsync(req.Prompt, ct);

        return Ok(new NaturalQueryResponse(answer, route));
    }
}
