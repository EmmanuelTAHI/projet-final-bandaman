using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Cours
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string matCode { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string ensMatricule { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string classeCode { get; set; } = string.Empty;

        [Required]
        public DateTime dateCours { get; set; }

        [Required]
        public TimeSpan heureDebut { get; set; }

        [Required]
        public TimeSpan heureFin { get; set; }

        [StringLength(50)]
        public string? salle { get; set; }

        [StringLength(500)]
        public string? contenuCours { get; set; }

        [StringLength(500)]
        public string? observations { get; set; }

        public bool coursRealise { get; set; } = false;

        public string? modifUser { get; set; }
        public DateTime? modifDate { get; set; }

        // 🔗 Navigation
        [ForeignKey("matCode")]
        public Matiere Matiere { get; set; }

        [ForeignKey("ensMatricule")]
        public Enseignant Enseignant { get; set; }

        [ForeignKey("classeCode")]
        public ClasseNiveau ClasseNiveau { get; set; }

        public ICollection<Absence> Absences { get; set; } = new List<Absence>();
    }
}
