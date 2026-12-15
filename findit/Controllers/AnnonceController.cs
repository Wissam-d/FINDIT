using FindIt.Data;
using FindIt.Models;
using FindIt.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FindIt.Controllers
{
    public class AnnonceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AnnonceController(ApplicationDbContext context, UserManager<Utilisateur> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: /Annonce/Index (Accueil public)
        public async Task<IActionResult> Index(string motCle, int? idCategorie, int? noTypeAnnonce)
        {
            var query = _context.Annonces
                .Include(a => a.Objet).ThenInclude(o => o.Categorie)
                .Include(a => a.TypeAnnonce)
                .Include(a => a.Photos)
                .Include(a => a.Utilisateur)
                .AsQueryable();

            if (!string.IsNullOrEmpty(motCle))
                query = query.Where(a => a.Titre.Contains(motCle) || a.Description.Contains(motCle) || a.Objet.Nom.Contains(motCle));

            if (idCategorie.HasValue)
                query = query.Where(a => a.Objet.IdCategorie == idCategorie.Value);

            if (noTypeAnnonce.HasValue)
                query = query.Where(a => a.NoTypeAnnonce == noTypeAnnonce.Value);

            var viewModel = new RechercheViewModel
            {
                MotCle = motCle ?? "",
                IdCategorie = idCategorie,
                NoTypeAnnonce = noTypeAnnonce,
                Resultats = await query.OrderByDescending(a => a.DatePublication).ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                TypesAnnonces = await _context.TypeAnnonces.ToListAsync()
            };

            return View(viewModel);
        }

        // GET: /Annonce/MyAnnonces
        [Authorize]
        public async Task<IActionResult> MyAnnonces()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var mesAnnonces = await _context.Annonces
                .Include(a => a.Objet).ThenInclude(o => o.Categorie)
                .Include(a => a.TypeAnnonce)
                .Include(a => a.Photos)
                .Include(a => a.Commentaires)
                .Where(a => a.UtilisateurId == userId)
                .OrderByDescending(a => a.DatePublication)
                .ToListAsync();

            return View(mesAnnonces);
        }

        // GET: /Annonce/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var annonce = await _context.Annonces
                .Include(a => a.Objet).ThenInclude(o => o.Categorie)
                .Include(a => a.TypeAnnonce)
                .Include(a => a.Photos)
                .Include(a => a.Utilisateur)
                .Include(a => a.Commentaires).ThenInclude(c => c.Utilisateur)
                .FirstOrDefaultAsync(a => a.IdAnnonce == id);

            if (annonce == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            var viewModel = new AnnonceDetailsViewModel
            {
                Annonce = annonce,
                EstProprietaire = userId != null && annonce.UtilisateurId == userId
            };

            return View(viewModel);
        }

        // GET: /Annonce/Create
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var viewModel = new AnnonceFormViewModel
            {
                Categories = await GetCategoriesSelectList(),
                TypesAnnonces = await GetTypesAnnoncesSelectList()
            };
            return View(viewModel);
        }

        // POST: /Annonce/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(AnnonceFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var objet = new Objet
                {
                    Nom = model.NomObjet,
                    Couleur = model.CouleurObjet,
                    Description = model.Description,
                    IdCategorie = model.IdCategorie
                };
                _context.Objets.Add(objet);
                await _context.SaveChangesAsync();

                var annonce = new Annonce
                {
                    Titre = model.Titre,
                    Description = model.Description,
                    DatePublication = DateTime.Now,
                    UtilisateurId = _userManager.GetUserId(User)!,
                    NoTypeAnnonce = model.NoTypeAnnonce,
                    IdObjet = objet.IdObjet
                };
                _context.Annonces.Add(annonce);
                await _context.SaveChangesAsync();

                if (model.NouvellesPhotos != null && model.NouvellesPhotos.Any())
                {
                    foreach (var photo in model.NouvellesPhotos)
                    {
                        string cheminFichier = await UploadPhoto(photo);
                        _context.Photos.Add(new Photo
                        {
                            IdAnnonce = annonce.IdAnnonce,
                            CheminFichier = cheminFichier,
                            DateAjout = DateTime.Now,
                            Actif = true
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Details), new { id = annonce.IdAnnonce });
            }

            model.Categories = await GetCategoriesSelectList();
            model.TypesAnnonces = await GetTypesAnnoncesSelectList();
            return View(model);
        }

        // GET: /Annonce/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var annonce = await _context.Annonces
                .Include(a => a.Objet)
                .Include(a => a.Photos)
                .FirstOrDefaultAsync(a => a.IdAnnonce == id);

            if (annonce == null) return NotFound();
            if (annonce.UtilisateurId != _userManager.GetUserId(User)) return Forbid();

            var viewModel = new AnnonceFormViewModel
            {
                IdAnnonce = annonce.IdAnnonce,
                Titre = annonce.Titre,
                Description = annonce.Description,
                IdCategorie = annonce.Objet.IdCategorie,
                NoTypeAnnonce = annonce.NoTypeAnnonce,
                NomObjet = annonce.Objet.Nom,
                CouleurObjet = annonce.Objet.Couleur,
                PhotosExistantes = annonce.Photos.Where(p => p.Actif).ToList(), // ⭐ Liste de Photo (entités)
                Categories = await GetCategoriesSelectList(),
                TypesAnnonces = await GetTypesAnnoncesSelectList()
            };

            return View(viewModel);
        }

        // POST: /Annonce/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, AnnonceFormViewModel model)
        {
            if (id != model.IdAnnonce) return NotFound();

            var annonce = await _context.Annonces
                .Include(a => a.Objet)
                .Include(a => a.Photos) // ⭐ Inclure les photos pour pouvoir les supprimer
                .FirstOrDefaultAsync(a => a.IdAnnonce == id);

            if (annonce == null) return NotFound();
            if (annonce.UtilisateurId != _userManager.GetUserId(User)) return Forbid();

            if (ModelState.IsValid)
            {
                annonce.Titre = model.Titre;
                annonce.Description = model.Description;
                annonce.NoTypeAnnonce = model.NoTypeAnnonce;
                annonce.Objet.Nom = model.NomObjet;
                annonce.Objet.Couleur = model.CouleurObjet;
                annonce.Objet.IdCategorie = model.IdCategorie;

                // ⭐ SUPPRESSION DES PHOTOS SÉLECTIONNÉES
                if (model.PhotosASupprimer != null && model.PhotosASupprimer.Any())
                {
                    foreach (var photoId in model.PhotosASupprimer)
                    {
                        var photo = annonce.Photos.FirstOrDefault(p => p.IdPhoto == photoId);
                        if (photo != null)
                        {
                            // Supprimer le fichier physique du serveur
                            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, photo.CheminFichier.TrimStart('/'));
                            if (System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                            }

                            // Supprimer l'entrée en base
                            _context.Photos.Remove(photo);
                        }
                    }
                }

                // ⭐ AJOUT DES NOUVELLES PHOTOS
                if (model.NouvellesPhotos != null && model.NouvellesPhotos.Any())
                {
                    foreach (var photo in model.NouvellesPhotos)
                    {
                        string cheminFichier = await UploadPhoto(photo);
                        _context.Photos.Add(new Photo
                        {
                            IdAnnonce = annonce.IdAnnonce,
                            CheminFichier = cheminFichier,
                            DateAjout = DateTime.Now,
                            Actif = true
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = annonce.IdAnnonce });
            }

            // Si erreur, recharger les listes et les photos existantes
            model.Categories = await GetCategoriesSelectList();
            model.TypesAnnonces = await GetTypesAnnoncesSelectList();
            model.PhotosExistantes = annonce.Photos.Where(p => p.Actif).ToList();
            return View(model);
        }

        // POST: /Annonce/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var annonce = await _context.Annonces.FindAsync(id);
            if (annonce == null) return NotFound();
            if (annonce.UtilisateurId != _userManager.GetUserId(User) && !User.IsInRole("Administrateur")) return Forbid();

            _context.Annonces.Remove(annonce);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyAnnonces));
        }

        // POST: /Annonce/AjouterCommentaire
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AjouterCommentaire(int IdAnnonce, string NouveauCommentaire)
        {
            if (string.IsNullOrWhiteSpace(NouveauCommentaire))
                return RedirectToAction(nameof(Details), new { id = IdAnnonce });

            var commentaire = new Commentaire
            {
                Contenu = NouveauCommentaire,
                DateCreation = DateTime.Now,
                EstModifie = false,
                UtilisateurId = _userManager.GetUserId(User)!,
                IdAnnonce = IdAnnonce
            };

            _context.Commentaires.Add(commentaire);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = IdAnnonce });
        }

        // --- Méthodes utilitaires ---
        private async Task<IEnumerable<SelectListItem>> GetCategoriesSelectList()
        {
            var categories = await _context.Categories.ToListAsync();
            return categories.Select(c => new SelectListItem { Value = c.IdCategorie.ToString(), Text = c.Nom });
        }

        private async Task<IEnumerable<SelectListItem>> GetTypesAnnoncesSelectList()
        {
            var types = await _context.TypeAnnonces.ToListAsync();
            return types.Select(t => new SelectListItem { Value = t.No.ToString(), Text = t.Libelle });
        }

        private async Task<string> UploadPhoto(IFormFile photo)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "annonces");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(photo.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(fileStream);
            }

            return "/images/annonces/" + uniqueFileName;
        }
    }
}