using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CurrencyConverter.Services;

public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(string username, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim("client_id", Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool ValidateCredentials(string username, string password)
    {
        // Simple validation for demo - in production, use proper user store
        var validUsers = new Dictionary<string, (string Password, string Role)>
        {
            { "admin", ("admin123", "Admin") },
            { "user", ("user123", "User") }
        };

        return validUsers.TryGetValue(username, out var user) && user.Password == password;
    }

    public string GetUserRole(string username)
    {
        var validUsers = new Dictionary<string, string>
        {
            { "admin", "Admin" },
            { "user", "User" }
        };

        return validUsers.GetValueOrDefault(username, "User");
    }
}
