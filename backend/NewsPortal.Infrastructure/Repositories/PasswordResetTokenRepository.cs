using Microsoft.EntityFrameworkCore;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Entities;
using NewsPortal.Infrastructure.Persistence;

namespace NewsPortal.Infrastructure.Repositories;

public sealed class PasswordResetTokenRepository
    : Repository<PasswordResetToken>, IPasswordResetTokenRepository
{
    public PasswordResetTokenRepository(
        ApplicationDBContext context)
        : base(context)
    {
    }

    public async Task<PasswordResetToken?> GetValidTokenAsync(
        string token)
    {
        return await dbSet
            .FirstOrDefaultAsync(t =>
                t.Token == token &&
                !t.IsUsed &&
                t.ExpiresAt > DateTime.UtcNow);
    }

    public async Task<IReadOnlyList<PasswordResetToken>> GetValidTokensByUserIdAsync(
        int userId)
    {
        return await dbSet
            .Where(t =>
                t.UserId == userId &&
                !t.IsUsed &&
                t.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();
    }
}
