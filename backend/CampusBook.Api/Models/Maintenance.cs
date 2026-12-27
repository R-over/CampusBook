namespace CampusBook.Api.Models;

public class Maintenance
{
    public int Id { get; set; }
    public int RessourceId { get; set; }
    public Ressource Ressource { get; set; } = null!;
    public int CreeeParId { get; set; }
    public Utilisateur CreeePar { get; set; } = null!;
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string Motif { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
