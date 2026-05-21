using Microsoft.Extensions.Options;
using Moq;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Identity;
using TaskManagement.Infrastructure.Services;
using TaskManagement.UnitTests.Helpers;

namespace TaskManagement.UnitTests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesUser_AndReturnsToken()
    {
        await using var db = TestDbContextFactory.Create();
        var passwordHasher = new PasswordHasherService();
        var tokenService = new JwtTokenService(Options.Create(new JwtSettings
        {
            Key = "TestSecretKey_Minimum32Characters!!",
            Issuer = "Test",
            Audience = "Test",
            ExpiryMinutes = 60
        }));

        var authService = new AuthService(db, passwordHasher, tokenService);

        var result = await authService.RegisterAsync(new RegisterRequest
        {
            Email = "test@example.com",
            Password = "Password123!",
            FullName = "Test User"
        });

        Assert.NotEmpty(result.Token);
        Assert.Equal("test@example.com", result.Email);
        Assert.Single(db.Users);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflictException()
    {
        await using var db = TestDbContextFactory.Create();
        var passwordHasher = new PasswordHasherService();
        var tokenService = new Mock<ITokenService>();
        var authService = new AuthService(db, passwordHasher, tokenService.Object);

        await authService.RegisterAsync(new RegisterRequest
        {
            Email = "dup@example.com",
            Password = "Password123!"
        });

        await Assert.ThrowsAsync<ConflictException>(() =>
            authService.RegisterAsync(new RegisterRequest
            {
                Email = "dup@example.com",
                Password = "Password456!"
            }));
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedException()
    {
        await using var db = TestDbContextFactory.Create();
        var passwordHasher = new PasswordHasherService();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "login@example.com",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, "CorrectPassword1!");
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var authService = new AuthService(db, passwordHasher, Mock.Of<ITokenService>());

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            authService.LoginAsync(new LoginRequest
            {
                Email = "login@example.com",
                Password = "WrongPassword1!"
            }));
    }
}
