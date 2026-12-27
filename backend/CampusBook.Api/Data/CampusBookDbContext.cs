using CampusBook.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusBook.Api.Data;

public class CampusBookDbContext : DbContext
{
    public CampusBookDbContext(
        DbContextOptions<CampusBookDbContext> options)
        : base(options)
    {
    }

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Ressource> Ressources => Set<Ressource>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<Signalement> Signalements => Set<Signalement>();

    public DbSet<HistoriqueReservation> HistoriquesReservations
        => Set<HistoriqueReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.ToTable("utilisateurs");

            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.Email).IsUnique();

            entity.Property(x => x.Nom)
                .IsRequired().HasMaxLength(100);

            entity.Property(x => x.Prenom)
                .IsRequired().HasMaxLength(100);

            entity.Property(x => x.Email)
                .IsRequired().HasMaxLength(255);

            entity.Property(x => x.MotDePasseHash)
                .IsRequired().HasMaxLength(500);

            entity.Property(x => x.Role)
                .HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.ToTable("categories");

            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.Nom).IsUnique();

            entity.Property(x => x.Nom)
                .IsRequired().HasMaxLength(100);

            entity.Property(x => x.Description)
                .HasMaxLength(1000);
        });

        modelBuilder.Entity<Ressource>(entity =>
        {
            entity.ToTable("ressources");

            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.CodeUnique).IsUnique();

            entity.Property(x => x.CodeUnique)
                .IsRequired().HasMaxLength(50);

            entity.Property(x => x.Nom)
                .IsRequired().HasMaxLength(150);

            entity.Property(x => x.Description)
                .HasMaxLength(2000);

            entity.Property(x => x.Localisation)
                .HasMaxLength(255);

            entity.HasOne(x => x.Categorie)
                .WithMany()
                .HasForeignKey(x => x.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservations", table =>
            {
                table.HasCheckConstraint(
                    "CK_Reservation_Dates",
                    "DateFin > DateDebut");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Statut)
                .HasConversion<string>().HasMaxLength(30);

            entity.Property(x => x.Motif)
                .HasMaxLength(1000);

            entity.Property(x => x.CommentaireAdmin)
                .HasMaxLength(1000);

            entity.HasIndex(x => new
            {
                x.RessourceId,
                x.Statut,
                x.DateDebut,
                x.DateFin
            });

            entity.HasIndex(x => x.DemandeurId);

            entity.HasOne(x => x.Ressource)
                .WithMany()
                .HasForeignKey(x => x.RessourceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Demandeur)
                .WithMany()
                .HasForeignKey(x => x.DemandeurId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.TraiteePar)
                .WithMany()
                .HasForeignKey(x => x.TraiteeParId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.ToTable("maintenances", table =>
            {
                table.HasCheckConstraint(
                    "CK_Maintenance_Dates",
                    "DateFin IS NULL OR DateFin > DateDebut");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Motif)
                .HasMaxLength(1000);

            entity.HasIndex(x => new
            {
                x.RessourceId,
                x.DateDebut,
                x.DateFin
            });

            entity.HasOne(x => x.Ressource)
                .WithMany()
                .HasForeignKey(x => x.RessourceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreeePar)
                .WithMany()
                .HasForeignKey(x => x.CreeeParId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Signalement>(entity =>
        {
            entity.ToTable("signalements");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Description)
                .IsRequired().HasMaxLength(2000);

            entity.Property(x => x.Statut)
                .HasConversion<string>().HasMaxLength(30);

            entity.HasOne(x => x.Ressource)
                .WithMany()
                .HasForeignKey(x => x.RessourceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Createur)
                .WithMany()
                .HasForeignKey(x => x.CreateurId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HistoriqueReservation>(entity =>
        {
            entity.ToTable("historiques_reservations");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.AncienStatut)
                .HasConversion<string>().HasMaxLength(30);

            entity.Property(x => x.NouveauStatut)
                .HasConversion<string>().HasMaxLength(30);

            entity.Property(x => x.Commentaire)
                .HasMaxLength(1000);

            entity.HasOne(x => x.Reservation)
                .WithMany()
                .HasForeignKey(x => x.ReservationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Acteur)
                .WithMany()
                .HasForeignKey(x => x.ActeurId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
