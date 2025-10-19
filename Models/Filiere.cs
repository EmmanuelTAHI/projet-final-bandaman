using pySeance7TAHI.Models;
using System.ComponentModel.DataAnnotations;

namespace pySeance7TAHI.Models
{
    public class Filiere
    {
        [Key]
        [StringLength(10)]
        public string filiCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string filiDesignation { get; set; } = string.Empty;

        public string? filiDescription { get; set; }

        // 🔗 Navigation
        public ICollection<ClasseNiveau> ClassesNiveau { get; set; } = new List<ClasseNiveau>();
    }
}
