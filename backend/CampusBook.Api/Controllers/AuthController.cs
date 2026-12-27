using CampusBook.Api.Data;
using CampusBook.Api.DTOs.Auth;
using CampusBook.Api.Models;
using CampusBook.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusBook.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly CampusBookDbContext _db;
    private readonly JwtService _jwtService;
    private readonly PasswordHasher<Utilisateur> _hasher;

    public AuthController(
        CampusBookDbContext db,
        JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
        _hasher = new PasswordHasher<Utilisateur>();
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var utilisateur = await _db.Utilisateurs
            .FirstOrDefaultAsync(x => x.Email == email);

        if (utilisateur == null || !utilisateur.EstActif)
        {
            return Unauthorized(new
            {
                message = "Identifiants incorrects."
            });
        }

        var verification = _hasher.VerifyHashedPassword(
            utilisateur,
            utilisateur.MotDePasseHash,
            request.MotDePasse
        );

        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Identifiants incorrects."
            });
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            utilisateur.MotDePasseHash = _hasher.HashPassword(
                utilisateur,
                request.MotDePasse
            );

            await _db.SaveChangesAsync();
        }

        return Ok(_jwtService.GenerateToken(utilisateur));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        var utilisateur = await _db.Utilisateurs
            .AsNoTracking()
            .Where(x => x.Id == userId && x.EstActif)
            .Select(x => new
            {
                x.Id,
                x.Nom,
                x.Prenom,
                x.Email,
                x.Role,
                x.EstActif
            })
            .FirstOrDefaultAsync();

        if (utilisateur == null)
            return Unauthorized();

        return Ok(utilisateur);
    }
}
