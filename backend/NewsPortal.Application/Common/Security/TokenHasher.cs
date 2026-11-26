using System.Security.Cryptography;
using System.Text;

namespace NewsPortal.Application.Common.Security;

/// <summary>
/// Random token generation and hashing. The raw token is only ever sent to the
/// user (e-mail link / client); the database stores only its SHA-256 hash.
/// </summary>
public static class TokenHasher
{
    /// <summary>Cryptographically secure, URL-safe random token.</summary>
    public static string GenerateToken(int byteLength = 32)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);

        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public static string Hash(string? token)
    {
        var normalizedToken = token ?? string.Empty;

        var bytes = Encoding.UTF8.GetBytes(normalizedToken);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
