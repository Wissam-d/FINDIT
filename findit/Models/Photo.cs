using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Photo
    {
        [Key]
        public int IdPhoto { get; set; }

        public DateTime DateAjout { get; set; } = DateTime.Now;

        public bool Actif { get; set; } = true;

        // Chemin physique de l'image (ex: /uploads/photos/abc.jpg)
        [Required]
        public string CheminFichier { get; set; } = string.Empty;

        // Clé étrangère
        public int IdAnnonce { get; set; }
        public Annonce? Annonce { get; set; }
    }
}