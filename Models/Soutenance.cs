using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Soutenance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string etuMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string titreMemoire { get; set; } = string.Empty;

        [StringLength(500)]
        public string? descriptionMemoire { get; set; }

        [Required]
        public DateTime dateSoutenance { get; set; }

        [Required]
        public TimeSpan heureDebut { get; set; }

        [Required]
        public TimeSpan heureFin { get; set; }

        [StringLength(50)]
        public string? salle { get; set; }

        [Required]
        [StringLength(10)]
        public string ensMatriculePresident { get; set; } = string.Empty;

        [StringLength(10)]
        public string? ensMatriculeRapporteur1 { get; set; }

        [StringLength(10)]
        public string? ensMatriculeRapporteur2 { get; set; }

        public decimal? noteSoutenance { get; set; }

        public decimal? noteMemoire { get; set; }

        public decimal? noteFinale { get; set; }

        [StringLength(20)]
        public string? statut { get; set; } // Programmé, Réalisé, Annulé

        [StringLength(500)]
        public string? observations { get; set; }

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("etuMatricule")]
        public Etudiant Etudiant { get; set; }

        [ForeignKey("ensMatriculePresident")]
        public Enseignant President { get; set; }

        [ForeignKey("ensMatriculeRapporteur1")]
        public Enseignant? Rapporteur1 { get; set; }

        [ForeignKey("ensMatriculeRapporteur2")]
        public Enseignant? Rapporteur2 { get; set; }
    }
}
