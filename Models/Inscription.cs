using pySeance7TAHI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Inscription
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }   // ⚠️ ajouté comme PK car ta table n’en avait pas

        [Required]
        [StringLength(10)]
        public string etuMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string classeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string anAcadem { get; set; } = string.Empty;

        public DateTime datelnscrip { get; set; }

        public decimal TotalScolarite { get; set; }
        public decimal totalRegle { get; set; }

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("etuMatricule")]
        public Etudiant Etudiant { get; set; }

        [ForeignKey("classeCode")]
        public ClasseNiveau ClasseNiveau { get; set; }

        public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}
