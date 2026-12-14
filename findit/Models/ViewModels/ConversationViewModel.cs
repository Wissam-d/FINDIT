using FindIt.Models;

namespace FindIt.Models.ViewModels
{
    public class ConversationViewModel
    {
        public Conversation Conversation { get; set; } = null!;
        public List<Message> Messages { get; set; } = new List<Message>();
        public Utilisateur AutreUtilisateur { get; set; } = null!;
        public string NouveauMessage { get; set; } = string.Empty;
    }
}