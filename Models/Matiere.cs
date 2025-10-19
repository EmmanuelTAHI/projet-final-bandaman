using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Matiere
    {
        [Key]
        [StringLength(10)]
        public string matCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string matDesignation { get; set; } = string.Empty;

        [StringLength(500)]
        public string? matDescription { get; set; }

        public int matCoefficient { get; set; } = 1;

        public int matVolumeHoraire { get; set; }

        [StringLength(10)]
        public string? classeCode { get; set; }

        public bool matActif { get; set; } = true;

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("classeCode")]
        public ClasseNiveau? ClasseNiveau { get; set; }

        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}
