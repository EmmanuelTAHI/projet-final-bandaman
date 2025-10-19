using Microsoft.EntityFrameworkCore;

namespace pySeance7TAHI.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<ClasseNiveau> ClassesNiveau { get; set; }
        public DbSet<Filiere> Filieres { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        
        // Nouveaux modèles pour la gestion universitaire complète
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Matiere> Matieres { get; set; }
        public DbSet<Cours> Cours { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<Honoraire> Honoraires { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<Soutenance> Soutenances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations pour éviter les conflits

            // Relation Etudiant -> ClasseNiveau
            modelBuilder.Entity<Etudiant>()
                .HasOne(e => e.ClasseActuelle)
                .WithMany()
                .HasForeignKey(e => e.etuClasseActuel)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation ClasseNiveau -> Filiere
            modelBuilder.Entity<ClasseNiveau>()
                .HasOne(c => c.Filiere)
                .WithMany(f => f.ClassesNiveau)
                .HasForeignKey(c => c.filiCode)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Inscription -> Etudiant
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.etuMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Inscription -> ClasseNiveau
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.ClasseNiveau)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.classeCode)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Paiement -> Inscription
            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Inscription)
                .WithMany(i => i.Paiements)
                .HasForeignKey(p => p.inscription_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Matiere -> ClasseNiveau
            modelBuilder.Entity<Matiere>()
                .HasOne(m => m.ClasseNiveau)
                .WithMany()
                .HasForeignKey(m => m.classeCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Cours -> Matiere
            modelBuilder.Entity<Cours>()
                .HasOne(c => c.Matiere)
                .WithMany(m => m.Cours)
                .HasForeignKey(c => c.matCode)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Cours -> Enseignant
            modelBuilder.Entity<Cours>()
                .HasOne(c => c.Enseignant)
                .WithMany(e => e.Cours)
                .HasForeignKey(c => c.ensMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Cours -> ClasseNiveau
            modelBuilder.Entity<Cours>()
                .HasOne(c => c.ClasseNiveau)
                .WithMany()
                .HasForeignKey(c => c.classeCode)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Absence -> Etudiant
            modelBuilder.Entity<Absence>()
                .HasOne(a => a.Etudiant)
                .WithMany(e => e.Absences)
                .HasForeignKey(a => a.etuMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Absence -> Cours
            modelBuilder.Entity<Absence>()
                .HasOne(a => a.Cours)
                .WithMany(c => c.Absences)
                .HasForeignKey(a => a.coursId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Honoraire -> Enseignant
            modelBuilder.Entity<Honoraire>()
                .HasOne(h => h.Enseignant)
                .WithMany(e => e.Honoraires)
                .HasForeignKey(h => h.ensMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Evaluation -> Etudiant
            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Etudiant)
                .WithMany(et => et.Evaluations)
                .HasForeignKey(e => e.etuMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Evaluation -> Matiere
            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Matiere)
                .WithMany(m => m.Evaluations)
                .HasForeignKey(e => e.matCode)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Evaluation -> Enseignant
            modelBuilder.Entity<Evaluation>()
                .HasOne(e => e.Enseignant)
                .WithMany(en => en.Evaluations)
                .HasForeignKey(e => e.ensMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relations Soutenance (plus complexes car plusieurs enseignants)
            modelBuilder.Entity<Soutenance>()
                .HasOne(s => s.Etudiant)
                .WithMany(e => e.Soutenances)
                .HasForeignKey(s => s.etuMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Soutenance -> Enseignant (Président)
            modelBuilder.Entity<Soutenance>()
                .HasOne(s => s.President)
                .WithMany()
                .HasForeignKey(s => s.ensMatriculePresident)
                .OnDelete(DeleteBehavior.Restrict);

            // Relation Soutenance -> Enseignant (Rapporteur1) - optionnelle
            modelBuilder.Entity<Soutenance>()
                .HasOne(s => s.Rapporteur1)
                .WithMany()
                .HasForeignKey(s => s.ensMatriculeRapporteur1)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Relation Soutenance -> Enseignant (Rapporteur2) - optionnelle
            modelBuilder.Entity<Soutenance>()
                .HasOne(s => s.Rapporteur2)
                .WithMany()
                .HasForeignKey(s => s.ensMatriculeRapporteur2)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Configuration des index pour améliorer les performances
            modelBuilder.Entity<Etudiant>()
                .HasIndex(e => e.etuMatricule)
                .IsUnique();

            modelBuilder.Entity<Enseignant>()
                .HasIndex(e => e.ensMatricule)
                .IsUnique();

            modelBuilder.Entity<Matiere>()
                .HasIndex(m => m.matCode)
                .IsUnique();

            modelBuilder.Entity<Filiere>()
                .HasIndex(f => f.filiCode)
                .IsUnique();

            modelBuilder.Entity<ClasseNiveau>()
                .HasIndex(c => c.classeCode)
                .IsUnique();

            // Configuration des types de données pour MySQL
            modelBuilder.Entity<Etudiant>()
                .Property(e => e.etuSoldeCourantDu)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Inscription>()
                .Property(i => i.TotalScolarite)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Inscription>()
                .Property(i => i.totalRegle)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Paiement>()
                .Property(p => p.montant)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Honoraire>()
                .Property(h => h.montantHeures)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Honoraire>()
                .Property(h => h.tauxHoraire)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Honoraire>()
                .Property(h => h.montantTotal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Honoraire>()
                .Property(h => h.montantVerse)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Evaluation>()
                .Property(e => e.note)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Evaluation>()
                .Property(e => e.noteMax)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Soutenance>()
                .Property(s => s.noteSoutenance)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Soutenance>()
                .Property(s => s.noteMemoire)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Soutenance>()
                .Property(s => s.noteFinale)
                .HasColumnType("decimal(18,2)");
        }
    }
}
