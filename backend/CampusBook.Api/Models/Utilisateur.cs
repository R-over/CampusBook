using CampusBook.Api.Enums;
using System.Text.Json.Serialization;

namespace CampusBook.Api.Models;

public class Utilisateur
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [JsonIgnore]
    public string MotDePasseHash { get; set; } = string.Empty;

    public RoleType Role { get; set; } = RoleType.ETUDIANT;
    public bool EstActif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DateModification { get; set; }
}
