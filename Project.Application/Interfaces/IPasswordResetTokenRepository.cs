using Project.Domain.Entities;

namespace Project.Application.Interfaces;

/// <summary>
/// Data access abstraction for <see cref="PasswordResetToken"/> entities.
/// </summary>
public interface IPasswordResetTokenRepository
{
    Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default);
    Task<PasswordResetToken?> GetByTokenHashWithUserAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
