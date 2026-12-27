namespace CampusBook.Api.DTOs.Ressources;

public class DisponibiliteDto
{
    public int RessourceId { get; set; }
    public string NomRessource { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public bool Disponible { get; set; }
    public string Message { get; set; } = string.Empty;
}
