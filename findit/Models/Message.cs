using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Message
    {
        [Key]
        public int IdMessage { get; set; }

        [Required]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateEnvoie { get; set; } = DateTime.Now;

        public bool EstLu { get; set; } = false;

        // Expéditeur
        public string ExpediteurId { get; set; } = string.Empty;
        public Utilisateur? Expediteur { get; set; }

        // Clé étrangère vers Conversation
        public int IdConversation { get; set; }
        public Conversation? Conversation { get; set; }
    }
}