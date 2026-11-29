using Microsoft.AspNetCore.Mvc;
using NetflixWatchLists.Api.Authentication;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Interfaces;

namespace NetflixWatchLists.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthenticationController(
    IAuthenticationService authenticationService,
    IAccessTokenService accessTokenService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType<AccessTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AccessTokenResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await authenticationService.AuthenticateAsync(request, cancellationToken);
        if (user is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Authentication failed.",
                Detail = "The email or password is incorrect."
            });
        }

        return Ok(accessTokenService.CreateToken(user));
    }
}
