using Microsoft.EntityFrameworkCore;
using NewsPortal.Application.Common.Security;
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
        var hashedToken = TokenHasher.Hash(token);

        return await dbSet.FirstOrDefaultAsync(t =>
            (t.Token == hashedToken || t.Token == token) &&
            !t.IsUsed &&
            t.ExpiresAt > DateTime.UtcNow);
    }

    public async Task RevokeAllValidForUserAsync(int userId)
    {
        var tokens = await dbSet
            .Where(t =>
                t.UserId == userId &&
                !t.IsUsed &&
                t.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.MarkAsUsed();
        }
    }
}