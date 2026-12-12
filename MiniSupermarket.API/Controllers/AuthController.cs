using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequestDto request)
    {
        string role;

        if (request.Username == "admin" && request.Password == "123456")
        {
            role = "Admin";
        }
        else if (request.Username == "cashier" && request.Password == "123456")
        {
            role = "Cashier";
        }
        else
        {
            return Unauthorized(new
            {
                success = false,
                message = "Sai tài khoản hoặc mật khẩu!"
            });
        }

        var token = GenerateJwtToken(request.Username, role);

        return Ok(new
        {
            success = true,
            token,
            role
        });
    }

    private string GenerateJwtToken(string username, string role)
    {
        var key = Encoding.UTF8.GetBytes(
            _configuration["JwtSettings:Secret"]
            ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            ]),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

public sealed class LoginRequestDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
