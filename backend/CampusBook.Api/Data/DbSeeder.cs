using CampusBook.Api.Enums;
using CampusBook.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusBook.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        CampusBookDbContext db,
        IConfiguration configuration)
    {
        if (!await db.Utilisateurs.AnyAsync())
        {
            var password = configuration["Demo:Password"]
                ?? throw new InvalidOperationException(
                    "Demo password is missing.");

            var hasher = new PasswordHasher<Utilisateur>();

            var utilisateurs = new List<Utilisateur>
            {
                new()
                {
                    Nom = "Administration",
                    Prenom = "CampusBook",
                    Email = "admin@campusbook.local",
                    Role = RoleType.ADMINISTRATEUR
                },
                new()
                {
                    Nom = "Demo",
                    Prenom = "Etudiant",
                    Email = "etudiant@campusbook.local",
                    Role = RoleType.ETUDIANT
                },
                new()
                {
                    Nom = "Demo",
                    Prenom = "Enseignant",
                    Email = "enseignant@campusbook.local",
                    Role = RoleType.ENSEIGNANT
                }
            };

            foreach (var utilisateur in utilisateurs)
            {
                utilisateur.MotDePasseHash =
                    hasher.HashPassword(utilisateur, password);
            }

            db.Utilisateurs.AddRange(utilisateurs);
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Categorie { Nom = "Salle de cours" },
                new Categorie { Nom = "Salle informatique" },
                new Categorie { Nom = "Laboratoire" },
                new Categorie { Nom = "Salle de reunion" },
                new Categorie { Nom = "Equipement" }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Ressources.AnyAsync())
        {
            var categories = await db.Categories
                .ToDictionaryAsync(c => c.Nom, c => c.Id);

            db.Ressources.AddRange(
                new Ressource
                {
                    CodeUnique = "SC-101",
                    Nom = "Salle 101",
                    CategorieId = categories["Salle de cours"],
                    Capacite = 40,
                    Localisation = "Bloc A",
                    Description = "Salle de cours standard"
                },
                new Ressource
                {
                    CodeUnique = "SC-102",
                    Nom = "Salle 102",
                    CategorieId = categories["Salle de cours"],
                    Capacite = 60,
                    Localisation = "Bloc A",
                    Description = "Salle avec projecteur"
                },
                new Ressource
                {
                    CodeUnique = "SI-201",
                    Nom = "Salle informatique 201",
                    CategorieId = categories["Salle informatique"],
                    Capacite = 30,
                    Localisation = "Bloc B"
                },
                new Ressource
                {
                    CodeUnique = "LAB-01",
                    Nom = "Laboratoire informatique",
                    CategorieId = categories["Laboratoire"],
                    Capacite = 24,
                    Localisation = "Bloc B"
                },
                new Ressource
                {
                    CodeUnique = "SR-01",
                    Nom = "Salle de reunion",
                    CategorieId = categories["Salle de reunion"],
                    Capacite = 15,
                    Localisation = "Administration"
                },
                new Ressource
                {
                    CodeUnique = "EQ-001",
                    Nom = "Videoprojecteur Epson",
                    CategorieId = categories["Equipement"],
                    Localisation = "Service technique"
                },
                new Ressource
                {
                    CodeUnique = "EQ-002",
                    Nom = "Ordinateur portable Dell",
                    CategorieId = categories["Equipement"],
                    Localisation = "Service technique"
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
