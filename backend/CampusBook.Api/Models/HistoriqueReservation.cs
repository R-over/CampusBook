using CampusBook.Api.Enums;

namespace CampusBook.Api.Models;

public class HistoriqueReservation
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public int? ActeurId { get; set; }
    public Utilisateur? Acteur { get; set; }
    public StatutReservation? AncienStatut { get; set; }
    public StatutReservation NouveauStatut { get; set; }
    public DateTime DateEvenement { get; set; } = DateTime.UtcNow;
    public string? Commentaire { get; set; }
}
