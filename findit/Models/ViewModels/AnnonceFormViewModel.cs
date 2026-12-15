using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FindIt.Models.ViewModels
{
    public class AnnonceFormViewModel
    {
        public int IdAnnonce { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [Display(Name = "Titre de l'annonce")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire.")]
        [Display(Name = "Description détaillée")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez choisir une catégorie.")]
        [Display(Name = "Catégorie d'objet")]
        public int IdCategorie { get; set; }

        [Required(ErrorMessage = "Veuillez choisir le type d'annonce.")]
        [Display(Name = "Type d'annonce")]
        public int NoTypeAnnonce { get; set; }

        [Required(ErrorMessage = "Le nom de l'objet est obligatoire.")]
        [Display(Name = "Nom de l'objet")]
        public string NomObjet { get; set; } = string.Empty;

        [Display(Name = "Couleur de l'objet")]
        public string CouleurObjet { get; set; } = string.Empty;

        [Display(Name = "Ajouter des photos")]
        public List<IFormFile>? NouvellesPhotos { get; set; }

        // Photos existantes (pour l'affichage)
        public List<Photo> PhotosExistantes { get; set; } = new List<Photo>();

        // ⭐ NOUVEAU : IDs des photos à supprimer
        public List<int> PhotosASupprimer { get; set; } = new List<int>();

        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> TypesAnnonces { get; set; } = new List<SelectListItem>();
    }
}