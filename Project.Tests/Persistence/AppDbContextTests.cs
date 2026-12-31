using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;

namespace Project.Tests.Persistence;

public class AppDbContextTests
{
    private static AppDbContext CreateInMemoryContext(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task SavingValidUserAndPasswordResetToken_Succeeds()
    {
        var dbName = Guid.NewGuid().ToString();
        var userId = Guid.NewGuid();
        var tokenId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var expiresAt = createdAt.AddHours(1);

        await using (var context = CreateInMemoryContext(dbName))
        {
            var user = new User
            {
                Id = userId,
                FullName = "Jane Doe",
                Email = "jane.doe@example.com",
                PasswordHash = "hashed-password-value",
                CreatedAt = createdAt
            };

            var resetToken = new PasswordResetToken
            {
                Id = tokenId,
                UserId = userId,
                TokenHash = "sha256-token-hash",
                ExpiresAt = expiresAt,
                UsedAt = null
            };

            context.Users.Add(user);
            context.PasswordResetTokens.Add(resetToken);
            var savedCount = await context.SaveChangesAsync();

            Assert.Equal(2, savedCount);
        }

        await using (var verificationContext = CreateInMemoryContext(dbName))
        {
            var savedUser = await verificationContext.Users.FindAsync(userId);
            var savedToken = await verificationContext.PasswordResetTokens.FindAsync(tokenId);

            Assert.NotNull(savedUser);
            Assert.Equal("Jane Doe", savedUser.FullName);
            Assert.Equal("jane.doe@example.com", savedUser.Email);
            Assert.Equal("hashed-password-value", savedUser.PasswordHash);

            Assert.NotNull(savedToken);
            Assert.Equal(userId, savedToken.UserId);
            Assert.Equal("sha256-token-hash", savedToken.TokenHash);
            Assert.Null(savedToken.UsedAt);
        }
    }

    [Fact]
    public void UserEntityMetadata_ConfiguresUniqueEmailMaxLengthAndRequiredFields()
    {
        using var context = CreateInMemoryContext();

        var userEntityType = context.Model.FindEntityType(typeof(User));
        Assert.NotNull(userEntityType);

        var emailProperty = userEntityType.FindProperty(nameof(User.Email));
        Assert.NotNull(emailProperty);
        Assert.False(emailProperty.IsNullable);
        Assert.Equal(255, emailProperty.GetMaxLength());

        var emailIndex = userEntityType.FindIndex(emailProperty);
        Assert.NotNull(emailIndex);
        Assert.True(emailIndex.IsUnique);

        var fullNameProperty = userEntityType.FindProperty(nameof(User.FullName));
        Assert.NotNull(fullNameProperty);
        Assert.False(fullNameProperty.IsNullable);

        var passwordHashProperty = userEntityType.FindProperty(nameof(User.PasswordHash));
        Assert.NotNull(passwordHashProperty);
        Assert.False(passwordHashProperty.IsNullable);
    }

    [Fact]
    public void PasswordResetTokenEntityMetadata_ConfiguresUniqueTokenHashAndCascadeDeleteForeignKey()
    {
        using var context = CreateInMemoryContext();

        var tokenEntityType = context.Model.FindEntityType(typeof(PasswordResetToken));
        Assert.NotNull(tokenEntityType);

        var tokenHashProperty = tokenEntityType.FindProperty(nameof(PasswordResetToken.TokenHash));
        Assert.NotNull(tokenHashProperty);
        Assert.False(tokenHashProperty.IsNullable);

        var tokenHashIndex = tokenEntityType.FindIndex(tokenHashProperty);
        Assert.NotNull(tokenHashIndex);
        Assert.True(tokenHashIndex.IsUnique);

        var userIdProperty = tokenEntityType.FindProperty(nameof(PasswordResetToken.UserId));
        Assert.NotNull(userIdProperty);

        var foreignKey = tokenEntityType.GetForeignKeys()
            .SingleOrDefault(fk => fk.Properties.Contains(userIdProperty));

        Assert.NotNull(foreignKey);
        Assert.Equal(typeof(User), foreignKey.PrincipalEntityType.ClrType);
        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [Fact]
    public async Task PasswordResetToken_LinksProperlyToUser_WithCascadeDelete()
    {
        var dbName = Guid.NewGuid().ToString();
        var userId = Guid.NewGuid();
        var tokenId = Guid.NewGuid();

        await using (var context = CreateInMemoryContext(dbName))
        {
            var user = new User
            {
                Id = userId,
                FullName = "John Smith",
                Email = "john.smith@example.com",
                PasswordHash = "hashed-secret",
                CreatedAt = DateTime.UtcNow
            };

            var token = new PasswordResetToken
            {
                Id = tokenId,
                User = user,
                TokenHash = "unique-reset-hash",
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };

            context.PasswordResetTokens.Add(token);
            await context.SaveChangesAsync();
        }

        await using (var context = CreateInMemoryContext(dbName))
        {
            var loadedToken = await context.PasswordResetTokens
                .Include(t => t.User)
                .SingleOrDefaultAsync(t => t.Id == tokenId);

            Assert.NotNull(loadedToken);
            Assert.Equal(userId, loadedToken.UserId);
            Assert.NotNull(loadedToken.User);
            Assert.Equal("john.smith@example.com", loadedToken.User.Email);

            var loadedUser = await context.Users
                .Include(u => u.PasswordResetTokens)
                .SingleOrDefaultAsync(u => u.Id == userId);

            Assert.NotNull(loadedUser);
            Assert.Single(loadedUser.PasswordResetTokens);
            Assert.Equal(tokenId, loadedUser.PasswordResetTokens.First().Id);

            context.Users.Remove(loadedUser);
            await context.SaveChangesAsync();

            Assert.Empty(await context.PasswordResetTokens.ToListAsync());
        }
    }
}
