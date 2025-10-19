using pySeance7TAHI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Paiement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int inscription_id { get; set; }

        public decimal montant { get; set; }

        [StringLength(20)]
        public string? type_paiement { get; set; }

        [StringLength(20)]
        public string? mode_paiement { get; set; }

        public DateTime date_paiement { get; set; }

        [StringLength(50)]
        public string? numero_recu { get; set; }

        [StringLength(50)]
        public string? banque { get; set; }

        [StringLength(100)]
        public string? reference_transaction { get; set; }

        [StringLength(20)]
        public string? statut { get; set; }

        public string? observations { get; set; }

        public DateTime date_creation { get; set; }

        // 🔗 Navigation
        [ForeignKey("inscription_id")]
        public Inscription Inscription { get; set; }
    }
}
