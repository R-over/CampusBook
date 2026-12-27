using CampusBook.Api.Data;
using CampusBook.Api.DTOs.Ressources;
using CampusBook.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace CampusBook.Api.Services;

public class DisponibiliteService
{
    private readonly CampusBookDbContext _db;

    public DisponibiliteService(CampusBookDbContext db)
    {
        _db = db;
    }

    public async Task<DisponibiliteDto?> VerifierAsync(
        int ressourceId,
        DateTime dateDebut,
        DateTime dateFin)
    {
        if (dateFin <= dateDebut)
        {
            throw new ArgumentException("Periode invalide.");
        }

        var ressource = await _db.Ressources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == ressourceId);

        if (ressource == null)
            return null;

        var resultat = new DisponibiliteDto
        {
            RessourceId = ressource.Id,
            NomRessource = ressource.Nom,
            DateDebut = dateDebut,
            DateFin = dateFin
        };

        if (!ressource.EstActive)
        {
            resultat.Disponible = false;
            resultat.Message = "Ressource desactivee.";
            return resultat;
        }

        var maintenance = await _db.Maintenances.AnyAsync(m =>
            m.RessourceId == ressourceId
            && m.DateDebut < dateFin
            && (m.DateFin == null || m.DateFin > dateDebut)
        );

        if (maintenance)
        {
            resultat.Disponible = false;
            resultat.Message = "Ressource en maintenance.";
            return resultat;
        }

        var conflit = await _db.Reservations.AnyAsync(r =>
            r.RessourceId == ressourceId
            && r.Statut == StatutReservation.ACCEPTEE
            && r.DateDebut < dateFin
            && r.DateFin > dateDebut
        );

        resultat.Disponible = !conflit;

        resultat.Message = conflit
            ? "Ce creneau est deja reserve."
            : "Ressource disponible.";

        return resultat;
    }
}
