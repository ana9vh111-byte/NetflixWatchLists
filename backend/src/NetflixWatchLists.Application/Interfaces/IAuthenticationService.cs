using NetflixWatchLists.Application.DTOs;

namespace NetflixWatchLists.Application.Interfaces;

public interface IAuthenticationService
{
    Task<AuthenticatedUserDto?> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}
