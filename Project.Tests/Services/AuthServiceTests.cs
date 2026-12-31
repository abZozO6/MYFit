using Moq;
using Project.Application.DTOs.Auth;
using Project.Application.Exceptions;
using Project.Application.Interfaces;
using Project.Application.Services;
using Project.Domain.Entities;

namespace Project.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IPasswordResetTokenRepository> _passwordResetTokenRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
    private readonly Mock<ITokenService> _tokenServiceMock = new();
    private readonly Mock<IEmailService> _emailServiceMock = new();
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _authService = new AuthService(
            _userRepositoryMock.Object,
            _passwordResetTokenRepositoryMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _emailServiceMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_HashesPasswordSavesUserAndReturnsAuthResponse()
    {
        var request = new RegisterRequestDto
        {
            FullName = "  Jane Doe  ",
            Email = "  Jane.Doe@Example.COM ",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        User? capturedUser = null;

        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync("jane.doe@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _passwordHasherMock
            .Setup(h => h.Hash("Password123!"))
            .Returns("$2a$11$hashedpassword");

        _userRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((user, _) => capturedUser = user)
            .Returns(Task.CompletedTask);

        _userRepositoryMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _tokenServiceMock
            .Setup(t => t.GenerateJwtToken(It.IsAny<User>()))
            .Returns("generated-jwt-token");

        var result = await _authService.RegisterAsync(request);

        Assert.NotNull(capturedUser);
        Assert.Equal("Jane Doe", capturedUser.FullName);
        Assert.Equal("jane.doe@example.com", capturedUser.Email);
        Assert.Equal("$2a$11$hashedpassword", capturedUser.PasswordHash);

        Assert.Equal("generated-jwt-token", result.Token);
        Assert.Equal(capturedUser.Id, result.User.Id);
        Assert.Equal("Jane Doe", result.User.FullName);
        Assert.Equal("jane.doe@example.com", result.User.Email);
        Assert.Null(typeof(UserResponseDto).GetProperty("PasswordHash"));

        _passwordHasherMock.Verify(h => h.Hash("Password123!"), Times.Once);
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflictException()
    {
        var request = new RegisterRequestDto
        {
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        _userRepositoryMock
            .Setup(r => r.ExistsByEmailAsync("jane.doe@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _authService.RegisterAsync(request));

        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _userRepositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwtAndUserWithoutPasswordHash()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = "$2a$11$hashedpassword"
        };

        var request = new LoginRequestDto
        {
            Email = "  JANE.DOE@EXAMPLE.COM  ",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync("jane.doe@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(h => h.Verify("Password123!", user.PasswordHash))
            .Returns(true);

        _tokenServiceMock
            .Setup(t => t.GenerateJwtToken(user))
            .Returns("valid-jwt-token");

        var result = await _authService.LoginAsync(request);

        Assert.Equal("valid-jwt-token", result.Token);
        Assert.Equal(user.Id, result.User.Id);
        Assert.Equal(user.FullName, result.User.FullName);
        Assert.Equal(user.Email, result.User.Email);
        Assert.Null(typeof(UserResponseDto).GetProperty("PasswordHash"));
    }

    [Fact]
    public async Task LoginAsync_NonExistentEmail_ThrowsUnauthorizedExceptionWithExactMessage()
    {
        var request = new LoginRequestDto
        {
            Email = "missing@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync("missing@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(request));

        Assert.Equal("Invalid email or password", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorizedExceptionWithExactMessage()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = "$2a$11$hashedpassword"
        };

        var request = new LoginRequestDto
        {
            Email = "jane.doe@example.com",
            Password = "WrongPassword!"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync("jane.doe@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(h => h.Verify("WrongPassword!", user.PasswordHash))
            .Returns(false);

        var exception = await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.LoginAsync(request));

        Assert.Equal("Invalid email or password", exception.Message);
    }

    [Fact]
    public async Task GetCurrentUserAsync_ExistingUser_ReturnsUserResponseDto()
    {
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = "$2a$11$hashedpassword"
        };

        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await _authService.GetCurrentUserAsync(userId);

        Assert.Equal(userId, result.Id);
        Assert.Equal("Jane Doe", result.FullName);
        Assert.Equal("jane.doe@example.com", result.Email);
    }

    [Fact]
    public async Task GetCurrentUserAsync_MissingUser_ThrowsUnauthorizedException()
    {
        var userId = Guid.NewGuid();

        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(() => _authService.GetCurrentUserAsync(userId));
    }
}
