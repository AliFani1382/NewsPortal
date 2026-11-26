
using System.Security.Cryptography;
using System.Text;

namespace NewsPortal.Application.Common.Security;

public static class TokenHasher
{
    public static string GenerateToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);

        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public static string Hash(string? token)
    {
        var normalizedToken = token ?? string.Empty;

        var bytes = Encoding.UTF8.GetBytes(normalizedToken);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
