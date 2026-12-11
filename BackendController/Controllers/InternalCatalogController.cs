using System.Security.Cryptography;
using System.Text;
using BackendController.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Repositorio.Interfaces;
namespace BackendController.Controllers;

[ApiController, Route("api/internal/games"), AllowAnonymous]
public class InternalCatalogController(IGameRepository repository, IOptions<McpOptions> options) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var expected = options.Value.ApiKey;
        var supplied = Request.Headers["X-Internal-Api-Key"].ToString();
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return Unauthorized();
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var suppliedBytes = Encoding.UTF8.GetBytes(supplied);
        if (expectedBytes.Length != suppliedBytes.Length || !CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes)) return Unauthorized();
        return Ok(await repository.GetAllAsync(ct));
    }
}
