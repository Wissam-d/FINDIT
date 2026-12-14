using findit.Models;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class TypeAnnonce
    {
        [Key]
        public int No { get; set; }

        [Required]
        [StringLength(50)]
        public string Libelle { get; set; } = string.Empty; // Ex: "Perdu", "Trouvé"

        public string Description { get; set; } = string.Empty;

        // Relation : Un type peut concerner plusieurs annonces
        public ICollection<Annonce> Annonces { get; set; } = new List<Annonce>();
    }
}