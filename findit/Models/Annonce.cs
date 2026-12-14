using findit.Models;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Annonce
    {
        [Key]
        public int IdAnnonce { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire.")]
        public string Description { get; set; } = string.Empty;

        public DateTime DatePublication { get; set; } = DateTime.Now;

        // Clés étrangères
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }

        public int NoTypeAnnonce { get; set; }
        public TypeAnnonce? TypeAnnonce { get; set; }

        public int IdObjet { get; set; }
        public Objet? Objet { get; set; }

        // Relations
        public ICollection<Photo> Photos { get; set; } = new List<Photo>();
        public ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
    }
}