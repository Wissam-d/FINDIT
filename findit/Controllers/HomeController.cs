using FindIt.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindIt.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // ⭐ Si l'utilisateur est connecté, on le redirige vers l'espace utilisateur
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Annonce");
            }

            // Statistiques pour la landing page
            ViewBag.TotalObjetsRetrouves = await _context.Annonces.CountAsync(a => a.NoTypeAnnonce == 2);
            ViewBag.TotalUtilisateurs = await _context.Users.CountAsync();

            // ⭐ Récupérer les 5 dernières annonces avec photos pour la composition visuelle
            var dernieresAnnonces = await _context.Annonces
                .Include(a => a.Photos)
                .Include(a => a.Objet).ThenInclude(o => o.Categorie)
                .OrderByDescending(a => a.DatePublication)
                .Take(5)
                .ToListAsync();

            return View(dernieresAnnonces);
        }
    }
}