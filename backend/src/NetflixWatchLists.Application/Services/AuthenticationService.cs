using Microsoft.AspNetCore.Identity;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Services;

public sealed class AuthenticationService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher) : IAuthenticationService
{
    public async Task<AuthenticatedUserDto?> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ApplicationValidationException("Email and password are required.");
        }

        var user = await userRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null)
        {
            return null;
        }

        var verificationResult = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        return verificationResult == PasswordVerificationResult.Failed
            ? null
            : new AuthenticatedUserDto(user.Id, user.Email);
    }
}
