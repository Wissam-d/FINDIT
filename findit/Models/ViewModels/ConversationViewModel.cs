using FindIt.Models;

namespace FindIt.Models.ViewModels
{
    public class ConversationViewModel
    {
        public Conversation Conversation { get; set; } = null!;
        public List<Message> Messages { get; set; } = new List<Message>();
        public Utilisateur AutreUtilisateur { get; set; } = null!;
        public string NouveauMessage { get; set; } = string.Empty;

        // Nouveaux champs pour l'affichage
        public string Initiales => AutreUtilisateur != null
            ? $"{AutreUtilisateur.Prenom?.Substring(0, 1)}{AutreUtilisateur.Nom?.Substring(0, 1)}"
            : "??";
        public string NomComplet => AutreUtilisateur != null
            ? $"{AutreUtilisateur.Prenom} {AutreUtilisateur.Nom}"
            : "Utilisateur inconnu";
        public string ObjetAssocie { get; set; } = string.Empty;
        public string? PhotoObjet { get; set; }
        public int IdAnnonceAssociee { get; set; }
        public int MessagesNonLus { get; set; }
    }
}