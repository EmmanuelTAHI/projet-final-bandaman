using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Enseignant
    {
        [Key]
        [StringLength(10)]
        public string ensMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ensNom { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ensPrenom { get; set; } = string.Empty;

        [EmailAddress]
        public string? ensEmail { get; set; }

        [StringLength(20)]
        public string? ensTelephone { get; set; }

        [StringLength(100)]
        public string? ensSpecialite { get; set; }

        [StringLength(50)]
        public string? ensGrade { get; set; }

        public DateTime? ensDateEmbauche { get; set; }

        public bool ensActif { get; set; } = true;

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
        public ICollection<Honoraire> Honoraires { get; set; } = new List<Honoraire>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}
