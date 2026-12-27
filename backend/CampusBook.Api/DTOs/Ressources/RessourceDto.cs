namespace CampusBook.Api.DTOs.Ressources;

public class RessourceDto
{
    public int Id { get; set; }
    public string CodeUnique { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategorieId { get; set; }
    public string Categorie { get; set; } = string.Empty;
    public int? Capacite { get; set; }
    public string Localisation { get; set; } = string.Empty;
    public bool EstActive { get; set; }
}
