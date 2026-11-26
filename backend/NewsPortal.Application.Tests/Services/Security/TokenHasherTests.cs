using NewsPortal.Application.Common.Security;

namespace NewsPortal.Application.Tests.Services.Security;

public class TokenHasherTests
{
    [Fact]
    public void Hash_IsDeterministicAndHex64()
    {
        var first = TokenHasher.Hash("abc");
        var second = TokenHasher.Hash("abc");

        Assert.Equal(first, second);
        Assert.Equal(64, first.Length);
        Assert.Matches("^[0-9A-F]{64}$", first);
    }

    [Fact]
    public void Hash_DiffersForDifferentInputs()
    {
        Assert.NotEqual(TokenHasher.Hash("abc"), TokenHasher.Hash("abd"));
    }

    [Fact]
    public void Hash_DoesNotReturnTheRawToken()
    {
        Assert.NotEqual("abc", TokenHasher.Hash("abc"));
    }

    [Fact]
    public void Hash_WhenNull_DoesNotThrow()
    {
        Assert.Equal(TokenHasher.Hash(string.Empty), TokenHasher.Hash(null));
    }

    [Fact]
    public void GenerateToken_ReturnsUniqueUrlSafeValues()
    {
        var first = TokenHasher.GenerateToken();
        var second = TokenHasher.GenerateToken();

        Assert.NotEqual(first, second);
        Assert.Matches("^[A-Za-z0-9_-]+$", first);
        Assert.True(first.Length >= 43);
    }
}
