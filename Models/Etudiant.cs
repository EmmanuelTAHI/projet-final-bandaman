using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using pySeance7TAHI.Models;

namespace pySeance7TAHI.Models
{
    public class Etudiant
    {
        [Key]
        [StringLength(10)]
        public string etuMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string etuClasseActuel { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string etuNom { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string etuPrenom { get; set; } = string.Empty;

        public DateTime etuDateNaiss { get; set; }

        public string? etuPhotoFaciale { get; set; }

        [EmailAddress]
        public string? etuEmail { get; set; }

        [StringLength(20)]
        public string? etuWhatsAppNum { get; set; }

        [StringLength(20)]
        public string? etuUrgenceNum { get; set; }

        public double? etuMoyAnGen { get; set; }

        public decimal? etuSoldeCourantDu { get; set; }

        [StringLength(50)]
        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("etuClasseActuel")]
        public ClasseNiveau? ClasseActuelle { get; set; }
        
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
        public ICollection<Absence> Absences { get; set; } = new List<Absence>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
        public ICollection<Soutenance> Soutenances { get; set; } = new List<Soutenance>();
    }
}
