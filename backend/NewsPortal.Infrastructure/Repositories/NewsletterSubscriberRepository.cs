
using Microsoft.EntityFrameworkCore;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Entities;
using NewsPortal.Infrastructure.Persistence;

namespace NewsPortal.Infrastructure.Repositories;

public sealed class NewsletterSubscriberRepository
    : Repository<NewsletterSubscriber>, INewsletterSubscriberRepository
{
    public NewsletterSubscriberRepository(ApplicationDBContext context)
        : base(context)
    {
    }

    public async Task<NewsletterSubscriber?> GetByEmailAsync(string email)
    {
        return await dbSet.FirstOrDefaultAsync(
            n => n.Email == email);
    }

    public async Task<NewsletterSubscriber?> GetByConfirmationTokenAsync(
        string token)
    {
        return await dbSet.FirstOrDefaultAsync(
            n => n.ConfirmationToken == token);
    }

    public async Task<NewsletterSubscriber?> GetByUnsubscribeTokenAsync(
        string token)
    {
        return await dbSet.FirstOrDefaultAsync(
            n => n.UnsubscribeToken == token);
    }
}
