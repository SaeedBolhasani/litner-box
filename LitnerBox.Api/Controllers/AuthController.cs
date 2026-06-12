using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dapper;
using LitnerBox.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace LitnerBox.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IDbConnection _db;
    private readonly IConfiguration _config;

    public AuthController(IDbConnection db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existing = await _db.QuerySingleOrDefaultAsync<User>(
            "SELECT id, username, email, password_hash AS PasswordHash, role, created_at AS CreatedAt, updated_at AS UpdatedAt FROM users WHERE email = @Email",
            new { request.Email });

        if (existing != null)
            return Conflict("Email already registered");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            Role = "user",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _db.ExecuteAsync(
            "INSERT INTO users (id, username, email, password_hash, role, created_at, updated_at) " +
            "VALUES (@Id, @Username, @Email, @PasswordHash, @Role, @CreatedAt, @UpdatedAt)",
            user);

        var token = GenerateJwt(user);
        return Ok(new AuthResponse(token, user.Username, user.Role));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _db.QuerySingleOrDefaultAsync<User>(
            "SELECT id, username, email, password_hash AS PasswordHash, role, created_at AS CreatedAt, updated_at AS UpdatedAt FROM users WHERE email = @Email",
            new { request.Email });

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var token = GenerateJwt(user);
        return Ok(new AuthResponse(token, user.Username, user.Role));
    }

    private string GenerateJwt(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: "LitnerBox",
            audience: "LitnerBox",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
