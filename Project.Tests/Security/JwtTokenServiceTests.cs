using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Project.Domain.Entities;
using Project.Infrastructure.Security;

namespace Project.Tests.Security;

public class JwtTokenServiceTests
{
    private const string TestKey = "super-secret-signing-key-for-unit-tests-123456";
    private const string TestIssuer = "TestIssuer";
    private const string TestAudience = "TestAudience";

    private static JwtTokenService CreateService()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = TestKey,
            ["Jwt:Issuer"] = TestIssuer,
            ["Jwt:Audience"] = TestAudience,
            ["Jwt:ExpiryMinutes"] = "30"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        return new JwtTokenService(configuration);
    }

    [Fact]
    public void GenerateJwtToken_ProducesValidTokenWithExpectedClaims()
    {
        var service = CreateService();
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Alice Tester",
            Email = "alice@example.com",
            PasswordHash = "hashed-value"
        };

        var tokenString = service.GenerateJwtToken(user);

        Assert.False(string.IsNullOrWhiteSpace(tokenString));

        var handler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = TestIssuer,
            ValidateAudience = true,
            ValidAudience = TestAudience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestKey)),
            ClockSkew = TimeSpan.Zero
        };

        var principal = handler.ValidateToken(tokenString, validationParameters, out var validatedToken);

        Assert.IsType<JwtSecurityToken>(validatedToken);
        var jwt = (JwtSecurityToken)validatedToken;
        Assert.Equal(SecurityAlgorithms.HmacSha256, jwt.Header.Alg);

        Assert.Equal(user.Id.ToString(), principal.FindFirstValue(ClaimTypes.NameIdentifier));
        Assert.Equal(user.Email, principal.FindFirstValue(ClaimTypes.Email));
        Assert.Equal(user.FullName, principal.FindFirstValue(ClaimTypes.Name));
    }

    [Fact]
    public void ComputeSha256Hash_IsDeterministicForSameInput()
    {
        var service = CreateService();
        const string rawToken = "sample-raw-reset-token";

        var hash1 = service.ComputeSha256Hash(rawToken);
        var hash2 = service.ComputeSha256Hash(rawToken);
        var differentHash = service.ComputeSha256Hash("different-raw-reset-token");

        Assert.Equal(64, hash1.Length);
        Assert.Equal(hash1, hash2);
        Assert.NotEqual(hash1, differentHash);
    }

    [Fact]
    public void GenerateSecureRandomToken_ProducesUniqueUrlSafeTokens()
    {
        var service = CreateService();

        var tokens = Enumerable.Range(0, 20)
            .Select(_ => service.GenerateSecureRandomToken())
            .ToList();

        Assert.Equal(tokens.Count, tokens.Distinct().Count());
        Assert.All(tokens, token =>
        {
            Assert.False(string.IsNullOrWhiteSpace(token));
            Assert.DoesNotContain("+", token);
            Assert.DoesNotContain("/", token);
            Assert.DoesNotContain("=", token);
        });
    }
}
