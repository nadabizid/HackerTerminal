using System;
using System.Collections.Generic;
using HackerTerminal.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerTerminal.Data;

public partial class HackerDbContext : DbContext
{
    public HackerDbContext(DbContextOptions<HackerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<HistoriqueCommande> HistoriqueCommandes { get; set; }

    public virtual DbSet<Joueur> Joueurs { get; set; }

    public virtual DbSet<Mission> Missions { get; set; }

    public virtual DbSet<Noeud> Noeuds { get; set; }

    public virtual DbSet<Progression> Progressions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<HistoriqueCommande>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("historique_commande");

            entity.HasIndex(e => e.JoueurId, "fk_hist_joueur");

            entity.HasIndex(e => e.MissionId, "fk_hist_mission");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Commande)
                .HasMaxLength(255)
                .HasColumnName("commande");
            entity.Property(e => e.DateCommande)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("date_commande");
            entity.Property(e => e.JoueurId)
                .HasColumnType("int(11)")
                .HasColumnName("joueur_id");
            entity.Property(e => e.MissionId)
                .HasColumnType("int(11)")
                .HasColumnName("mission_id");

            entity.HasOne(d => d.Joueur).WithMany(p => p.HistoriqueCommandes)
                .HasForeignKey(d => d.JoueurId)
                .HasConstraintName("fk_hist_joueur");

            entity.HasOne(d => d.Mission).WithMany(p => p.HistoriqueCommandes)
                .HasForeignKey(d => d.MissionId)
                .HasConstraintName("fk_hist_mission");
        });

        modelBuilder.Entity<Joueur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("joueur");

            entity.HasIndex(e => e.Pseudo, "pseudo").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.DateInscription)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("date_inscription");
            entity.Property(e => e.MotDePasse)
                .HasMaxLength(255)
                .HasColumnName("mot_de_passe");
            entity.Property(e => e.Pseudo)
                .HasMaxLength(50)
                .HasColumnName("pseudo");
            entity.Property(e => e.Score)
                .HasColumnType("int(11)")
                .HasColumnName("score");
        });

        modelBuilder.Entity<Mission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("mission");

            entity.HasIndex(e => e.Numero, "numero").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Histoire)
                .HasColumnType("text")
                .HasColumnName("histoire");
            entity.Property(e => e.Indice)
                .HasColumnType("text")
                .HasColumnName("indice");
            entity.Property(e => e.Numero)
                .HasColumnType("int(11)")
                .HasColumnName("numero");
            entity.Property(e => e.Objectif)
                .HasMaxLength(255)
                .HasColumnName("objectif");
            entity.Property(e => e.Points)
                .HasDefaultValueSql("'100'")
                .HasColumnType("int(11)")
                .HasColumnName("points");
            entity.Property(e => e.ReponseAttendue)
                .HasMaxLength(100)
                .HasColumnName("reponse_attendue");
            entity.Property(e => e.Titre)
                .HasMaxLength(100)
                .HasColumnName("titre");
        });

        modelBuilder.Entity<Noeud>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("noeud");

            entity.HasIndex(e => e.MissionId, "fk_noeud_mission");

            entity.HasIndex(e => e.ParentId, "fk_noeud_parent");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Cache).HasColumnName("cache");
            entity.Property(e => e.Contenu)
                .HasColumnType("text")
                .HasColumnName("contenu");
            entity.Property(e => e.MissionId)
                .HasColumnType("int(11)")
                .HasColumnName("mission_id");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.ParentId)
                .HasColumnType("int(11)")
                .HasColumnName("parent_id");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .HasColumnName("type");

            entity.HasOne(d => d.Mission).WithMany(p => p.Noeuds)
                .HasForeignKey(d => d.MissionId)
                .HasConstraintName("fk_noeud_mission");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_noeud_parent");
        });

        modelBuilder.Entity<Progression>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("progression");

            entity.HasIndex(e => e.MissionId, "fk_prog_mission");

            entity.HasIndex(e => new { e.JoueurId, e.MissionId }, "uq_prog").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.DateFin)
                .HasColumnType("datetime")
                .HasColumnName("date_fin");
            entity.Property(e => e.IndicesUtilises)
                .HasColumnType("int(11)")
                .HasColumnName("indices_utilises");
            entity.Property(e => e.JoueurId)
                .HasColumnType("int(11)")
                .HasColumnName("joueur_id");
            entity.Property(e => e.MissionId)
                .HasColumnType("int(11)")
                .HasColumnName("mission_id");
            entity.Property(e => e.NbCommandes)
                .HasColumnType("int(11)")
                .HasColumnName("nb_commandes");
            entity.Property(e => e.Terminee).HasColumnName("terminee");

            entity.HasOne(d => d.Joueur).WithMany(p => p.Progressions)
                .HasForeignKey(d => d.JoueurId)
                .HasConstraintName("fk_prog_joueur");

            entity.HasOne(d => d.Mission).WithMany(p => p.Progressions)
                .HasForeignKey(d => d.MissionId)
                .HasConstraintName("fk_prog_mission");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
