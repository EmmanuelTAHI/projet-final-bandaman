using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace pySeance7TAHI.Models
{
    public class Categorie
    {
        [Key]
        public int CategorieId { get; set; }

        [Required]
        [Display(Name = "Code catégorie")]
        [StringLength(10)]
        public string CatCode { get; set; } = "";

        [Required]
        [Display(Name = "Désignation")]
        [StringLength(50)]
        public string CatDesignation { get; set; } = "";

        [Display(Name = "Description")]
        [StringLength(50)]
        public string? CatDescription { get; set; }

        [Required]
        [Column("ModifDate")]
        public DateTime ModifDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        [Column("ModifUser")]
        public string ModifUser { get; set; } = ""; // non nullable
    }
}
