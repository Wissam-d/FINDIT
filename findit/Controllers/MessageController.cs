using FindIt.Data;
using FindIt.Models;
using FindIt.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindIt.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

        public MessageController(ApplicationDbContext context, UserManager<Utilisateur> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Message/Index (Liste des conversations)
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var conversations = await _context.Conversations
                .Include(c => c.Participants)
                .Include(c => c.Messages)
                .Where(c => c.Participants.Any(p => p.Id == userId))
                .OrderByDescending(c => c.Messages.Any() ? c.Messages.Max(m => m.DateEnvoie) : c.DateCreation)
                .ToListAsync();

            return View(conversations);
        }

        // GET: /Message/Conversation/5 (Affichage d'une conversation)
        public async Task<IActionResult> Conversation(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var conversation = await _context.Conversations
                .Include(c => c.Participants)
                .Include(c => c.Messages).ThenInclude(m => m.Expediteur)
                .FirstOrDefaultAsync(c => c.IdConversation == id && c.Participants.Any(p => p.Id == userId));

            if (conversation == null) return NotFound();

            var autreUtilisateur = conversation.Participants.FirstOrDefault(p => p.Id != userId);
            if (autreUtilisateur == null) return NotFound();

            var viewModel = new ConversationViewModel
            {
                Conversation = conversation,
                Messages = conversation.Messages.OrderBy(m => m.DateEnvoie).ToList(),
                AutreUtilisateur = autreUtilisateur
            };

            return View(viewModel);
        }

        // POST: /Message/Envoyer (Envoyer un message)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int idConversation, string contenu)
        {
            if (string.IsNullOrWhiteSpace(contenu))
                return RedirectToAction(nameof(Conversation), new { id = idConversation });

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            // Vérifier que l'utilisateur fait partie de la conversation
            var conversation = await _context.Conversations
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c => c.IdConversation == idConversation && c.Participants.Any(p => p.Id == userId));

            if (conversation == null) return Forbid();

            var message = new Message
            {
                Contenu = contenu,
                DateEnvoie = DateTime.Now,
                EstLu = false,
                ExpediteurId = userId,
                IdConversation = idConversation
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Conversation), new { id = idConversation });
        }

        // POST: /Message/Contacter (Créer ou ouvrir une conversation depuis une annonce)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contacter(int idAnnonce)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var annonce = await _context.Annonces.FindAsync(idAnnonce);
            if (annonce == null) return NotFound();

            // Ne pas se contacter soi-même
            if (annonce.UtilisateurId == userId)
                return RedirectToAction("Details", "Annonce", new { id = idAnnonce });

            // Vérifier si une conversation existe déjà entre ces deux utilisateurs
            var conversationExistante = await _context.Conversations
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c =>
                    c.Participants.Any(p => p.Id == userId) &&
                    c.Participants.Any(p => p.Id == annonce.UtilisateurId));

            if (conversationExistante != null)
            {
                return RedirectToAction(nameof(Conversation), new { id = conversationExistante.IdConversation });
            }

            // Créer une nouvelle conversation
            var user = await _userManager.FindByIdAsync(userId);
            var owner = await _userManager.FindByIdAsync(annonce.UtilisateurId);

            if (user == null || owner == null) return NotFound();

            var nouvelleConversation = new Conversation
            {
                DateCreation = DateTime.Now,
                Participants = new List<Utilisateur> { user, owner }
            };

            _context.Conversations.Add(nouvelleConversation);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Conversation), new { id = nouvelleConversation.IdConversation });
        }
    }
}