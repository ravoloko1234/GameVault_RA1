using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BackendController.Options;
using BackendController.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Modelo.Contracts;
using Modelo.Entidades;
using Repositorio.Interfaces;
namespace BackendController.Controllers;

[ApiController, Route("api/[controller]"), AllowAnonymous]
public class AuthController(
    IOptions<JwtOptions> jwtOptions,
    IPersistenceResolver persistenceResolver) : ControllerBase
{
    private IUserRepository Users => persistenceResolver.Resolve<IUserRepository>();

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 8)
            return BadRequest("Indica un usuario y una contraseña de al menos 8 caracteres.");

        var username = req.Username.Trim();
        var (hash, salt) = HashPassword(req.Password);
        var user = new AppUser
        {
            Username = username,
            PasswordHash = hash + ":" + salt,
            Role = "User"
        };
        if (!await Users.AddAsync(user, ct))
            return Conflict("El usuario ya existe.");

        return Ok(new { message = "Usuario registrado correctamente." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req, CancellationToken ct)
    {
        var user = await Users.FindByUsernameAsync(req.Username, ct);
        if (user is null)
            return Unauthorized("Credenciales incorrectas.");

        var parts = user.PasswordHash.Split(':', 2);
        if (parts.Length != 2 || !VerifyPassword(req.Password, parts[0], parts[1]))
            return Unauthorized("Credenciales incorrectas.");

        var settings = jwtOptions.Value;
        var expires = DateTime.UtcNow.AddMinutes(settings.Minutes);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key));
        var token = new JwtSecurityToken(
            settings.Issuer, settings.Audience, claims, expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return Ok(new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), expires, user.Username));
    }

    private static (string Hash, string Salt) HashPassword(string password)
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, 120000, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
    }

    private static bool VerifyPassword(string password, string hash, string salt)
    {
        var actual = Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(salt), 120000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(hash));
    }
}
