using FindIt.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FindIt.Data
{
    public class ApplicationDbContext : IdentityDbContext<Utilisateur>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ==================== DbSet ====================
        public DbSet<Annonce> Annonces { get; set; }
        public DbSet<Objet> Objets { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<TypeAnnonce> TypeAnnonces { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public DbSet<Commentaire> Commentaires { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Administrateur> Administrateurs { get; set; }

        // ==================== Configuration des relations ====================
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Message -> Expéditeur (Utilisateur)
            builder.Entity<Message>()
                .HasOne(m => m.Expediteur)
                .WithMany(u => u.MessagesEnvoyes)
                .HasForeignKey(m => m.ExpediteurId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Message -> Conversation
            builder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.IdConversation)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Relation Many-to-Many Conversation <-> Utilisateur
            builder.Entity<Conversation>()
                .HasMany(c => c.Participants)
                .WithMany()
                .UsingEntity(j => j.ToTable("ConversationParticipants"));

            // 4. Annonce -> Utilisateur
            builder.Entity<Annonce>()
                .HasOne(a => a.Utilisateur)
                .WithMany(u => u.Annonces)
                .HasForeignKey(a => a.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. Annonce -> Photo
            builder.Entity<Photo>()
                .HasOne(p => p.Annonce)
                .WithMany(a => a.Photos)
                .HasForeignKey(p => p.IdAnnonce)
                .OnDelete(DeleteBehavior.Cascade);

            // 6. Annonce -> Commentaire
            builder.Entity<Commentaire>()
                .HasOne(c => c.Annonce)
                .WithMany(a => a.Commentaires)
                .HasForeignKey(c => c.IdAnnonce)
                .OnDelete(DeleteBehavior.Cascade);

            // 7. Notification -> Utilisateur
            builder.Entity<Notification>()
                .HasOne(n => n.Utilisateur)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);

            // 8. Objet -> Categorie
            builder.Entity<Objet>()
                .HasOne(o => o.Categorie)
                .WithMany(c => c.Objets)
                .HasForeignKey(o => o.IdCategorie)
                .OnDelete(DeleteBehavior.Restrict);

            // 9. Annonce -> Objet
            builder.Entity<Annonce>()
                .HasOne(a => a.Objet)
                .WithMany(o => o.Annonces)
                .HasForeignKey(a => a.IdObjet)
                .OnDelete(DeleteBehavior.Cascade);

            // 10. Annonce -> TypeAnnonce
            builder.Entity<Annonce>()
                .HasOne(a => a.TypeAnnonce)
                .WithMany(t => t.Annonces)
                .HasForeignKey(a => a.NoTypeAnnonce)
                .OnDelete(DeleteBehavior.Restrict);

            // 11. Commentaire -> Utilisateur
            builder.Entity<Commentaire>()
                .HasOne(c => c.Utilisateur)
                .WithMany(u => u.Commentaires)
                .HasForeignKey(c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}