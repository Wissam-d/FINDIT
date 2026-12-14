using System.ComponentModel.DataAnnotations;

namespace FindIt.Models.ViewModels
{
    public class ProfilViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Format de téléphone invalide.")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;
    }
}