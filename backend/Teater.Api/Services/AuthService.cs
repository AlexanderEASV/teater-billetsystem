using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Teater.Api.Data;
using Teater.Api.Dtos;
using Teater.Api.Entities;

namespace Teater.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public string? Login(LoginDto dto)
    {
        var medarbejder = _db.Medarbejdere.FirstOrDefault(m => m.Brugernavn == dto.Brugernavn);
        if (medarbejder == null)
        {
            return null;
        }

        var hasher = new PasswordHasher<Medarbejder>();
        var resultat = hasher.VerifyHashedPassword(medarbejder, medarbejder.PasswordHash, dto.Password);
        if (resultat == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return LavToken(medarbejder);
    }

    private string LavToken(Medarbejder medarbejder)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, medarbejder.Brugernavn),
            new Claim(ClaimTypes.Role, medarbejder.Rolle)
        };

        var noegle = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var signering = new SigningCredentials(noegle, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: signering);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}