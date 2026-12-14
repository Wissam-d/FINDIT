using findit.Models;
using System.ComponentModel.DataAnnotations;

namespace FindIt.Models
{
    public class Conversation
    {
        [Key]
        public int IdConversation { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Relation Many-to-Many avec les participants (RG08 : au moins 2 utilisateurs)
        public ICollection<Utilisateur> Participants { get; set; } = new List<Utilisateur>();

        // Un fil de discussion contient plusieurs messages
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}