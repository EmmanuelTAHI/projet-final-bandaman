using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Honoraire
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string ensMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string anAcadem { get; set; } = string.Empty;

        [Required]
        public int mois { get; set; }

        [Required]
        public decimal montantHeures { get; set; }

        [Required]
        public int nombreHeures { get; set; }

        [Required]
        public decimal tauxHoraire { get; set; }

        [Required]
        public decimal montantTotal { get; set; }

        public decimal? montantVerse { get; set; }

        public DateTime? dateVersement { get; set; }

        [StringLength(20)]
        public string? statut { get; set; } // En attente, Payé, Annulé

        [StringLength(500)]
        public string? observations { get; set; }

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("ensMatricule")]
        public Enseignant Enseignant { get; set; }
    }
}
