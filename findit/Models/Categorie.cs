using findit.Models;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Categorie
    {
        [Key]
        public int IdCategorie { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Relation : Une catégorie contient plusieurs objets
        public ICollection<Objet> Objets { get; set; } = new List<Objet>();
    }
}