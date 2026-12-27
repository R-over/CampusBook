using CampusBook.Api.Models;
using CampusBook.Api.DTOs.Auth;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CampusBook.Api.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public LoginResponse GenerateToken(Utilisateur utilisateur)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key missing");

        var expiration = DateTime.UtcNow.AddMinutes(
            _configuration.GetValue<int>("Jwt:ExpirationMinutes", 60)
        );

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                utilisateur.Id.ToString()
            ),
            new Claim(
                ClaimTypes.Email,
                utilisateur.Email
            ),
            new Claim(
                ClaimTypes.Name,
                utilisateur.Prenom + " " + utilisateur.Nom
            ),
            new Claim(
                ClaimTypes.Role,
                utilisateur.Role.ToString()
            ),
            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            )
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new LoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration,
            Id = utilisateur.Id,
            Nom = utilisateur.Nom,
            Prenom = utilisateur.Prenom,
            Email = utilisateur.Email,
            Role = utilisateur.Role.ToString()
        };
    }
}
