using CampusBook.Api.Enums;

namespace CampusBook.Api.Models;

public class Signalement
{
    public int Id { get; set; }
    public int RessourceId { get; set; }
    public Ressource Ressource { get; set; } = null!;
    public int CreateurId { get; set; }
    public Utilisateur Createur { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public StatutSignalement Statut { get; set; } = StatutSignalement.OUVERT;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DateResolution { get; set; }
}
