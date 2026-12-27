namespace CampusBook.Api.Models;

public class Ressource
{
    public int Id { get; set; }
    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;
    public string CodeUnique { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? Capacite { get; set; }
    public string Localisation { get; set; } = string.Empty;
    public bool EstActive { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DateModification { get; set; }
}
