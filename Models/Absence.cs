using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Absence
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string etuMatricule { get; set; } = string.Empty;

        [Required]
        public int coursId { get; set; }

        [Required]
        public DateTime dateAbsence { get; set; }

        [StringLength(20)]
        public string? typeAbsence { get; set; } // Justifiée, Non justifiée

        [StringLength(500)]
        public string? motif { get; set; }

        [StringLength(500)]
        public string? justificatif { get; set; }

        public bool absenceJustifiee { get; set; } = false;

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("etuMatricule")]
        public Etudiant Etudiant { get; set; }

        [ForeignKey("coursId")]
        public Cours Cours { get; set; }
    }
}
