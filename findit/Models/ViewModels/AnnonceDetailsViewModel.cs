using FindIt.Models;

namespace FindIt.Models.ViewModels
{
    public class AnnonceDetailsViewModel
    {
        public Annonce Annonce { get; set; } = null!;
        public string NouveauCommentaire { get; set; } = string.Empty;
        public bool EstProprietaire { get; set; }
        public bool DejaContacte { get; set; }
    }
}