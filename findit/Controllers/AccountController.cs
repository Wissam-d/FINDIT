using FindIt.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FindIt.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly SignInManager<Utilisateur> _signInManager;

        public AccountController(UserManager<Utilisateur> userManager, SignInManager<Utilisateur> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // --- CONNEXION TEMPORAIRE ---
        [HttpGet]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string motDePasse, string returnUrl = "/")
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new Utilisateur
                {
                    UserName = email,
                    Email = email,
                    Nom = "Test",
                    Prenom = "Utilisateur",
                    Telephone = "0600000000",
                    IsActive = true
                };
                await _userManager.CreateAsync(user, motDePasse);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            // ⭐ MODIFICATION : Toujours rediriger vers l'espace utilisateur après connexion
            return RedirectToAction("Index", "Annonce");
        }

        // --- INSCRIPTION TEMPORAIRE ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string nom, string prenom, string email, string telephone, string motDePasse)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(motDePasse))
            {
                ViewBag.Error = "Email et mot de passe obligatoires.";
                return View();
            }

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                ViewBag.Error = "Cet email est déjà utilisé.";
                return View();
            }

            var newUser = new Utilisateur
            {
                UserName = email,
                Email = email,
                Nom = nom,
                Prenom = prenom,
                Telephone = telephone,
                IsActive = true,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(newUser, motDePasse);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(newUser, isPersistent: false);
                return RedirectToAction("Index", "Annonce");
            }

            ViewBag.Error = string.Join(" ", result.Errors.Select(e => e.Description));
            return View();
        }

        // --- DÉCONNEXION ---
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            // ⭐ MODIFICATION : Rediriger vers la landing page après déconnexion
            return RedirectToAction("Index", "Home");
        }
    }
}