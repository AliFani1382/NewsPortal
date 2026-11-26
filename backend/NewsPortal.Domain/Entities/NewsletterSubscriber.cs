
using NewsPortal.Domain.Common;

namespace NewsPortal.Domain.Entities;

public class NewsletterSubscriber : BaseEntity
{
    public string Email { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public string? ConfirmationToken { get; private set; }

    public DateTime? ConfirmationTokenExpiresAt { get; private set; }

    public string? UnsubscribeToken { get; private set; }

    private NewsletterSubscriber()
    {
    }

    public NewsletterSubscriber(
        string email,
        string confirmationToken,
        DateTime confirmationTokenExpiresAt,
        string unsubscribeToken)
    {
        Email = email;
        ConfirmationToken = confirmationToken;
        ConfirmationTokenExpiresAt = confirmationTokenExpiresAt;
        UnsubscribeToken = unsubscribeToken;

        IsActive = false;
        CreatedDate = DateTime.UtcNow;
    }

    public bool HasValidConfirmationToken()
    {
        return !IsActive
            && ConfirmationToken is not null
            && ConfirmationTokenExpiresAt > DateTime.UtcNow;
    }

    public bool HasValidUnsubscribeToken(string token)
    {
        return IsActive
            && UnsubscribeToken == token;
    }

    public void ConfirmSubscription(string unsubscribeToken)
    {
        IsActive = true;

        ConfirmationToken = null;
        ConfirmationTokenExpiresAt = null;

        UnsubscribeToken = unsubscribeToken;

        UpdatedAt = DateTime.UtcNow;
    }

    public void Unsubscribe()
    {
        IsActive = false;
        UnsubscribeToken = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ReplaceConfirmationToken(
    string confirmationToken,
    DateTime expiresAt,
    string unsubscribeToken)
    {
        IsActive = false;

        ConfirmationToken = confirmationToken;
        ConfirmationTokenExpiresAt = expiresAt;
        UnsubscribeToken = unsubscribeToken;

        UpdatedAt = DateTime.UtcNow;
    }
}
