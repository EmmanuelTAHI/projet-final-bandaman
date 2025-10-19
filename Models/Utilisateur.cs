using System;
using System.ComponentModel.DataAnnotations;

namespace pySeance7TAHI.Models
{
    public class Utilisateur
    {
        [Key]
        public string UtilisateurId { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string UserLogin { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string UserPassword { get; set; } = string.Empty;

        [Required, StringLength(40)]
        public string UserName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string UserSurname { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string UserPhotoUrl { get; set; } = ""; // non nullable

        [Required]
        public DateTime ModifDate { get; set; } = DateTime.Now;

        [Required, StringLength(40)]
        public string ModifUser { get; set; } = string.Empty;
    }
}
