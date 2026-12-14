using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Notification
    {
        [Key]
        public int IdNotif { get; set; }

        [Required]
        [StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        public string Contenu { get; set; } = string.Empty;

        public DateTime DateEnvoie { get; set; } = DateTime.Now;

        public bool EstLu { get; set; } = false;

        // Clé étrangère vers Utilisateur
        public string UtilisateurId { get; set; } = string.Empty;
        public Utilisateur? Utilisateur { get; set; }
    }
}