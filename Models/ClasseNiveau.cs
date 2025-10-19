using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using pySeance7TAHI.Models;


namespace pySeance7TAHI.Models
{
    public class ClasseNiveau
    {
        [Key]
        [StringLength(10)]
        public string classeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string classeDesignation { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string filiCode { get; set; } = string.Empty;

        [StringLength(50)]
        public string? classeSallePrinci { get; set; }

        [StringLength(50)]
        public string? classeNomDelegue { get; set; }

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("filiCode")]
        public Filiere Filiere { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
