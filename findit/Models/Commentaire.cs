using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Commentaire
    {
        [Key]
        public int IdCommentaire { get; set; }

        [Required(ErrorMessage = "Le contenu du commentaire est obligatoire.")]
        [StringLength(500)]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public bool EstModifie { get; set; } = false;

        // Clé étrangère vers Utilisateur
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }

        // Clé étrangère vers Annonce
        public int IdAnnonce { get; set; }
        public Annonce? Annonce { get; set; }
    }
}