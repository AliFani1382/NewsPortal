using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Repositories;

public interface IPasswordResetTokenRepository
    : IRepository<PasswordResetToken>
{
    /// <param name="token">The stored (hashed) token value.</param>
    Task<PasswordResetToken?> GetValidTokenAsync(
        string token);

    Task<IReadOnlyList<PasswordResetToken>> GetValidTokensByUserIdAsync(
        int userId);
}
