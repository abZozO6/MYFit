using Project.Infrastructure.Security;

namespace Project.Tests.Security;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher _hasher = new();

    [Fact]
    public void Hash_ProducesNonPlainTextHash_AndCorrectPasswordVerifiesTrue()
    {
        const string password = "StrongPassword!123";

        var hash = _hasher.Hash(password);

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual(password, hash);
        Assert.True(_hasher.Verify(password, hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        const string password = "StrongPassword!123";
        var hash = _hasher.Hash(password);

        var result = _hasher.Verify("WrongPassword!999", hash);

        Assert.False(result);
    }

    [Theory]
    [InlineData("", "some-hash")]
    [InlineData("password", "")]
    [InlineData("password", "   ")]
    public void Verify_EmptyPasswordOrHash_ReturnsFalse(string password, string hash)
    {
        Assert.False(_hasher.Verify(password, hash));
    }
}
