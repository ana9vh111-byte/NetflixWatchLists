using Microsoft.AspNetCore.Identity;
using Moq;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Application.Services;
using NetflixWatchLists.Domain.Entities;
using Xunit;

namespace NetflixWatchLists.UnitTests.Services;

public sealed class AuthenticationServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher<User>> _passwordHasher = new();
    private readonly AuthenticationService _service;

    public AuthenticationServiceTests()
    {
        _service = new AuthenticationService(_userRepository.Object, _passwordHasher.Object);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsUser_WhenCredentialsAreValid()
    {
        var user = new User { Id = 7, Email = "demo@watchlists.local", PasswordHash = "stored-hash" };
        _userRepository
            .Setup(repository => repository.GetByEmailAsync("demo@watchlists.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.VerifyHashedPassword(user, user.PasswordHash, "Demo123!"))
            .Returns(PasswordVerificationResult.Success);

        var result = await _service.AuthenticateAsync(
            new LoginRequest(" demo@watchlists.local ", "Demo123!"));

        Assert.Equal(new AuthenticatedUserDto(7, "demo@watchlists.local"), result);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNull_WhenPasswordIsInvalid()
    {
        var user = new User { Id = 7, Email = "demo@watchlists.local", PasswordHash = "stored-hash" };
        _userRepository
            .Setup(repository => repository.GetByEmailAsync("demo@watchlists.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(hasher => hasher.VerifyHashedPassword(user, user.PasswordHash, "wrong"))
            .Returns(PasswordVerificationResult.Failed);

        var result = await _service.AuthenticateAsync(
            new LoginRequest("demo@watchlists.local", "wrong"));

        Assert.Null(result);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNull_WhenUserDoesNotExist()
    {
        _userRepository
            .Setup(repository => repository.GetByEmailAsync("missing@watchlists.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _service.AuthenticateAsync(
            new LoginRequest("missing@watchlists.local", "anything"));

        Assert.Null(result);
        _passwordHasher.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("", "password")]
    [InlineData("user@example.com", " ")]
    public async Task AuthenticateAsync_Throws_WhenCredentialsAreMissing(string email, string password)
    {
        await Assert.ThrowsAsync<ApplicationValidationException>(() =>
            _service.AuthenticateAsync(new LoginRequest(email, password)));
    }
}
