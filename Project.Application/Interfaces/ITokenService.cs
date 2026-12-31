using Project.Domain.Entities;

namespace Project.Application.Interfaces;

/// <summary>
/// Provides JWT generation, cryptographically secure token creation, and token hashing.
/// </summary>
public interface ITokenService
{
    string GenerateJwtToken(User user);
    string GenerateSecureRandomToken();
    string ComputeSha256Hash(string rawToken);
}
