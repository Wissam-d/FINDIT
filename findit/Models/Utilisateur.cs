using findit.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Utilisateur : IdentityUser
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50)]
        public string Prenom { get; set; } = string.Empty;

        [Phone]
        public string Telephone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Relations
        public ICollection<Annonce> Annonces { get; set; } = new List<Annonce>();
        public ICollection<Message> MessagesEnvoyes { get; set; } = new List<Message>();
        public ICollection<Message> MessagesRecus { get; set; } = new List<Message>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
    }

    public class Administrateur : Utilisateur
    {
    }
}