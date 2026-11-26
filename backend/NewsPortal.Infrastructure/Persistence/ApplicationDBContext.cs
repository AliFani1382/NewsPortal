using Microsoft.EntityFrameworkCore;
using NewsPortal.Domain.Common;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Persistence
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public DbSet<News> News => Set<News>();
        public DbSet<NewsImage> NewsImages => Set<NewsImage>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<NewsReaction> NewsReactions => Set<NewsReaction>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<PasswordResetToken> PasswordResetTokens
    => Set<PasswordResetToken>();

        public DbSet<EmailVerificationToken> EmailVerificationTokens
    => Set<EmailVerificationToken>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<NewsletterSubscriber> NewsletterSubscribers
    => Set<NewsletterSubscriber>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<NewsTag> NewsTags => Set<NewsTag>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDBContext).Assembly);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditInformation();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();
            return base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }

        /// <summary>
        /// Entities such as News, Tag, User or NewsTag have no constructor that
        /// sets CreatedDate, so they used to be stored as 0001-01-01.
        /// UpdatedAt is also kept up to date for every modified entity.
        /// </summary>
        private void ApplyAuditInformation()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added &&
                    entry.Entity.CreatedDate == default)
                {
                    entry.Entity.CreatedDate = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = now;
                }
            }
        }
    }
}
