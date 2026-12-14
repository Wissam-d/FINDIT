using findit.Models;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Objet
    {
        [Key]
        public int IdObjet { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(50)]
        public string Couleur { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Clé étrangère vers Categorie
        public int IdCategorie { get; set; }
        public Categorie? Categorie { get; set; }

        // Relation : Un objet peut être lié à plusieurs annonces
        public ICollection<Annonce> Annonces { get; set; } = new List<Annonce>();
    }
}