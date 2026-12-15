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

        // GET: /Message/Index (Liste des conversations + Chat actif)
        public async Task<IActionResult> Index(int? id)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            // Récupérer toutes les conversations de l'utilisateur
            var conversations = await _context.Conversations
                .Include(c => c.Participants)
                .Include(c => c.Messages).ThenInclude(m => m.Expediteur)
                .Where(c => c.Participants.Any(p => p.Id == userId))
                .OrderByDescending(c => c.Messages.Any() ? c.Messages.Max(m => m.DateEnvoie) : c.DateCreation)
                .ToListAsync();

            // Déterminer la conversation active
            int activeConversationId = id ?? (conversations.Any() ? conversations.First().IdConversation : 0);

            var activeConversation = conversations.FirstOrDefault(c => c.IdConversation == activeConversationId);

            // Si l'utilisateur clique sur une conversation, on marque ses messages comme lus
            if (activeConversation != null)
            {
                var messagesNonLus = activeConversation.Messages.Where(m => m.ExpediteurId != userId && !m.EstLu).ToList();
                if (messagesNonLus.Any())
                {
                    foreach (var msg in messagesNonLus) msg.EstLu = true;
                    await _context.SaveChangesAsync();
                }
            }

            // Construire le ViewModel principal
            var viewModel = new ConversationViewModel
            {
                Conversation = activeConversation,
                Messages = activeConversation?.Messages.OrderBy(m => m.DateEnvoie).ToList() ?? new List<Message>(),
                AutreUtilisateur = activeConversation?.Participants.FirstOrDefault(p => p.Id != userId),
                MessagesNonLus = conversations.Sum(c => c.Messages.Count(m => m.ExpediteurId != userId && !m.EstLu)),
            };

            // Informations sur l'objet associé (via le dernier message ou le premier message)
            if (activeConversation != null && activeConversation.Messages.Any())
            {
                // On ne stocke pas directement l'annonce dans la conversation, on peut chercher par le contenu ou par le titre
                // Pour simplifier, on affiche le premier message comme titre
                viewModel.ObjetAssocie = activeConversation.Messages.FirstOrDefault()?.Contenu ?? "Conversation";
                viewModel.PhotoObjet = null;
                viewModel.IdAnnonceAssociee = 0;
            }

            // Passer la liste des conversations à la vue via ViewBag
            ViewBag.Conversations = conversations;
            ViewBag.ActiveId = activeConversationId;
            ViewBag.UserId = userId;

            return View(viewModel);
        }

        // POST: /Message/Envoyer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int idConversation, string contenu)
        {
            if (string.IsNullOrWhiteSpace(contenu))
                return RedirectToAction(nameof(Index), new { id = idConversation });

            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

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

            return RedirectToAction(nameof(Index), new { id = idConversation });
        }

        // POST: /Message/Contacter
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contacter(int idAnnonce)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Challenge();

            var annonce = await _context.Annonces.FindAsync(idAnnonce);
            if (annonce == null) return NotFound();

            if (annonce.UtilisateurId == userId)
                return RedirectToAction("Details", "Annonce", new { id = idAnnonce });

            var conversationExistante = await _context.Conversations
                .Include(c => c.Participants)
                .FirstOrDefaultAsync(c =>
                    c.Participants.Any(p => p.Id == userId) &&
                    c.Participants.Any(p => p.Id == annonce.UtilisateurId));

            if (conversationExistante != null)
            {
                return RedirectToAction(nameof(Index), new { id = conversationExistante.IdConversation });
            }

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

            return RedirectToAction(nameof(Index), new { id = nouvelleConversation.IdConversation });
        }

        // GET: /Message/GetNotifications
        public async Task<IActionResult> GetNotifications()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Json(new { count = 0, items = new List<object>() });

            var messagesNonLus = await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Conversation)
                    .ThenInclude(c => c.Participants)
                .Where(m => !m.EstLu && m.ExpediteurId != userId &&
                            m.Conversation.Participants.Any(p => p.Id == userId))
                .OrderByDescending(m => m.DateEnvoie)
                .ToListAsync();

            var items = messagesNonLus
                .GroupBy(m => m.Conversation.IdConversation)
                .Select(g => new
                {
                    idConversation = g.Key,
                    expediteur = g.First().Expediteur != null
                        ? $"{g.First().Expediteur.Prenom} {g.First().Expediteur.Nom}"
                        : "Utilisateur inconnu",
                    apercu = g.First().Contenu,
                    date = g.First().DateEnvoie.ToString("dd/MM HH:mm"),
                    nonLus = g.Count()
                })
                .ToList();

            return Json(new { count = messagesNonLus.Count, items });
        }
    }
}