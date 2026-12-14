using FindIt.Models;

namespace FindIt.Models.ViewModels
{
    public class RechercheViewModel
    {
        public string MotCle { get; set; } = string.Empty;
        public int? IdCategorie { get; set; }
        public int? NoTypeAnnonce { get; set; }

        public List<Annonce> Resultats { get; set; } = new List<Annonce>();
        public List<Categorie> Categories { get; set; } = new List<Categorie>();
        public List<TypeAnnonce> TypesAnnonces { get; set; } = new List<TypeAnnonce>();
    }
}