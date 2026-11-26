
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Repositories;

public interface INewsletterSubscriberRepository
    : IRepository<NewsletterSubscriber>
{
    Task<NewsletterSubscriber?> GetByEmailAsync(string email);

    Task<NewsletterSubscriber?> GetByConfirmationTokenAsync(
        string token);

    Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(
        string token);
}
