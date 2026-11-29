using NetflixWatchLists.Application.DTOs;

namespace NetflixWatchLists.Api.Authentication;

public interface IAccessTokenService
{
    AccessTokenResponse CreateToken(AuthenticatedUserDto user);
}
