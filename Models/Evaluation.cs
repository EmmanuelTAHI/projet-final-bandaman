using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Evaluation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string etuMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string matCode { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ensMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string anAcadem { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string typeEvaluation { get; set; } = string.Empty; // CC, TP, Examen, etc.

        [Required]
        public DateTime dateEvaluation { get; set; }

        [Required]
        public decimal note { get; set; }

        [Required]
        public decimal noteMax { get; set; } = 20;

        [StringLength(500)]
        public string? commentaires { get; set; }

        public bool noteDefinitive { get; set; } = false;

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("etuMatricule")]
        public Etudiant Etudiant { get; set; }

        [ForeignKey("matCode")]
        public Matiere Matiere { get; set; }

        [ForeignKey("ensMatricule")]
        public Enseignant Enseignant { get; set; }
    }
}
