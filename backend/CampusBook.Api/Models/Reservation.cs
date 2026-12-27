using CampusBook.Api.Enums;

namespace CampusBook.Api.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RessourceId { get; set; }
    public Ressource Ressource { get; set; } = null!;
    public int DemandeurId { get; set; }
    public Utilisateur Demandeur { get; set; } = null!;
    public int? TraiteeParId { get; set; }
    public Utilisateur? TraiteePar { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Motif { get; set; } = string.Empty;
    public StatutReservation Statut { get; set; } = StatutReservation.EN_ATTENTE;
    public string? CommentaireAdmin { get; set; }
    public DateTime DateDemande { get; set; } = DateTime.UtcNow;
    public DateTime? DateDecision { get; set; }
    public DateTime? DateAnnulation { get; set; }
}
