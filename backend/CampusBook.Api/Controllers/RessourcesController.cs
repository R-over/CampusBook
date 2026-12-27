using CampusBook.Api.Data;
using CampusBook.Api.DTOs.Ressources;
using CampusBook.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusBook.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ressources")]
public class RessourcesController : ControllerBase
{
    private readonly CampusBookDbContext _db;
    private readonly DisponibiliteService _disponibilite;

    public RessourcesController(
        CampusBookDbContext db,
        DisponibiliteService disponibilite)
    {
        _db = db;
        _disponibilite = disponibilite;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? recherche,
        [FromQuery] int? categorieId,
        [FromQuery] int? capaciteMin)
    {
        if (capaciteMin < 0)
            return BadRequest(new
            {
                message = "Capacite invalide."
            });

        var query = _db.Ressources
            .AsNoTracking()
            .AsQueryable();

        if (!User.IsInRole("ADMINISTRATEUR"))
            query = query.Where(r => r.EstActive);

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var terme = recherche.Trim();

            query = query.Where(r =>
                r.Nom.Contains(terme)
                || r.CodeUnique.Contains(terme)
                || r.Description.Contains(terme)
                || r.Localisation.Contains(terme)
            );
        }

        if (categorieId.HasValue)
        {
            query = query.Where(r =>
                r.CategorieId == categorieId.Value);
        }

        if (capaciteMin.HasValue)
        {
            query = query.Where(r =>
                r.Capacite >= capaciteMin.Value);
        }

        var ressources = await query
            .OrderBy(r => r.Nom)
            .Select(r => new RessourceDto
            {
                Id = r.Id,
                CodeUnique = r.CodeUnique,
                Nom = r.Nom,
                Description = r.Description,
                CategorieId = r.CategorieId,
                Categorie = r.Categorie.Nom,
                Capacite = r.Capacite,
                Localisation = r.Localisation,
                EstActive = r.EstActive
            })
            .ToListAsync();

        return Ok(ressources);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ressource = await _db.Ressources
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RessourceDto
            {
                Id = r.Id,
                CodeUnique = r.CodeUnique,
                Nom = r.Nom,
                Description = r.Description,
                CategorieId = r.CategorieId,
                Categorie = r.Categorie.Nom,
                Capacite = r.Capacite,
                Localisation = r.Localisation,
                EstActive = r.EstActive
            })
            .FirstOrDefaultAsync();

        if (ressource == null)
            return NotFound();

        if (!ressource.EstActive
            && !User.IsInRole("ADMINISTRATEUR"))
            return NotFound();

        return Ok(ressource);
    }

    [HttpGet("{id:int}/disponibilite")]
    public async Task<IActionResult> GetDisponibilite(
        int id,
        [FromQuery] DateTimeOffset? dateDebut,
        [FromQuery] DateTimeOffset? dateFin)
    {
        if (!dateDebut.HasValue || !dateFin.HasValue)
        {
            return BadRequest(new
            {
                message = "Les deux dates sont obligatoires."
            });
        }

        if (dateFin <= dateDebut)
        {
            return BadRequest(new
            {
                message = "La date de fin doit suivre la date de debut."
            });
        }

        if (dateDebut.Value.UtcDateTime < DateTime.UtcNow)
        {
            return BadRequest(new
            {
                message = "Le creneau doit etre dans le futur."
            });
        }

        if (!User.IsInRole("ADMINISTRATEUR"))
        {
            var visible = await _db.Ressources.AnyAsync(
                r => r.Id == id && r.EstActive);

            if (!visible)
                return NotFound();
        }

        var resultat = await _disponibilite.VerifierAsync(
            id,
            dateDebut.Value.UtcDateTime,
            dateFin.Value.UtcDateTime
        );

        if (resultat == null)
            return NotFound();

        return Ok(resultat);
    }
}
