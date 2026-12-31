using System.ComponentModel.DataAnnotations;
using Project.Application.DTOs.Auth;

namespace Project.Tests.DTOs;

public class AuthDtoValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void RegisterRequestDto_ValidData_PassesValidation()
    {
        var dto = new RegisterRequestDto
        {
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        var results = ValidateModel(dto);

        Assert.Empty(results);
    }

    [Fact]
    public void RegisterRequestDto_PasswordShorterThan8Chars_FailsValidation()
    {
        var dto = new RegisterRequestDto
        {
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            Password = "Short1!",
            ConfirmPassword = "Short1!"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(RegisterRequestDto.Password)));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing-domain@")]
    [InlineData("@missing-local.com")]
    public void RegisterRequestDto_InvalidEmail_FailsValidation(string invalidEmail)
    {
        var dto = new RegisterRequestDto
        {
            FullName = "Jane Doe",
            Email = invalidEmail,
            Password = "Password123!",
            ConfirmPassword = "Password123!"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(RegisterRequestDto.Email)));
    }

    [Fact]
    public void RegisterRequestDto_MismatchedConfirmPassword_FailsValidation()
    {
        var dto = new RegisterRequestDto
        {
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            Password = "Password123!",
            ConfirmPassword = "DifferentPassword123!"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(RegisterRequestDto.ConfirmPassword)));
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("invalid@")]
    public void LoginRequestDto_InvalidEmail_FailsValidation(string invalidEmail)
    {
        var dto = new LoginRequestDto
        {
            Email = invalidEmail,
            Password = "Password123!"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(LoginRequestDto.Email)));
    }

    [Fact]
    public void LoginRequestDto_ValidData_PassesValidation()
    {
        var dto = new LoginRequestDto
        {
            Email = "jane.doe@example.com",
            Password = "Password123!"
        };

        var results = ValidateModel(dto);

        Assert.Empty(results);
    }

    [Fact]
    public void ForgotPasswordRequestDto_InvalidEmail_FailsValidation()
    {
        var dto = new ForgotPasswordRequestDto
        {
            Email = "not-an-email"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ForgotPasswordRequestDto.Email)));
    }

    [Fact]
    public void ResetPasswordRequestDto_MismatchedConfirmPassword_FailsValidation()
    {
        var dto = new ResetPasswordRequestDto
        {
            Token = "reset-token",
            NewPassword = "NewPassword123!",
            ConfirmPassword = "DifferentPassword123!"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ResetPasswordRequestDto.ConfirmPassword)));
    }

    [Fact]
    public void ResetPasswordRequestDto_ShortNewPassword_FailsValidation()
    {
        var dto = new ResetPasswordRequestDto
        {
            Token = "reset-token",
            NewPassword = "short",
            ConfirmPassword = "short"
        };

        var results = ValidateModel(dto);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ResetPasswordRequestDto.NewPassword)));
    }
}
