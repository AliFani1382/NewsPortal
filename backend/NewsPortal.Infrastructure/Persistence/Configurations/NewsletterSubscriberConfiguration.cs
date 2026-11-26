using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Infrastructure.Persistence.Configurations;

public class NewsletterSubscriberConfiguration
    : IEntityTypeConfiguration<NewsletterSubscriber>
{
    public void Configure(EntityTypeBuilder<NewsletterSubscriber> builder)
    {
        builder.Property(n => n.Email)
            .IsRequired()
            .HasMaxLength(320);

        // Only SHA-256 hashes (64 hex characters) are stored.
        builder.Property(n => n.ConfirmationToken)
            .HasMaxLength(64);

        builder.Property(n => n.UnsubscribeToken)
            .HasMaxLength(64);

        builder.HasIndex(n => n.Email)
            .IsUnique();

        builder.HasIndex(n => n.ConfirmationToken);

        builder.HasIndex(n => n.UnsubscribeToken);
    }
}
