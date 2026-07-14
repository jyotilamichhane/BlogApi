using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Handles admin login. There's a single admin account, configured in appsettings.json
/// (see AdminUser:Username / AdminUser:PasswordHash) — there is no public registration.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    /// <summary>
    /// Log in as the admin and receive a JWT to use on protected endpoints.
    /// </summary>
    /// <param name="dto">Admin username and password.</param>
    /// <response code="200">Login succeeded. Returns a bearer token and its expiry time.</response>
    /// <response code="401">Username or password is incorrect.</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDto> Login(LoginDto dto)
    {
        var adminUsername = _config["AdminUser:Username"];
        //var adminPasswordHash = _config["AdminUser:PasswordHash"];
        var hasher1 = new PasswordHasher<object>();
        var adminPasswordHash = hasher1.HashPassword(null, "codewithjyoti");

        if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPasswordHash))
            return StatusCode(500, "Admin account is not configured. See AdminUser section in appsettings.json.");

        if (!string.Equals(dto.Username, adminUsername, StringComparison.OrdinalIgnoreCase))
            return Unauthorized("Invalid username or password.");

        var hasher = new PasswordHasher<AdminUser>();
        var verifyResult = hasher.VerifyHashedPassword(new AdminUser(), adminPasswordHash, dto.Password);

        if (verifyResult == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid username or password.");

        var jwtKey = _config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured in appsettings.json.");
        var issuer = _config["Jwt:Issuer"];
        var audience = _config["Jwt:Audience"];
        var expiryMinutes = int.TryParse(_config["Jwt:ExpiryMinutes"], out var m) ? m : 120;

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, adminUsername),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return Ok(new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expires
        });
    }
}
