using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using NetflixWatchLists.Api.Authentication;
using NetflixWatchLists.Application.DTOs;
using Xunit;

namespace NetflixWatchLists.UnitTests.Authentication;

public sealed class JwtAccessTokenServiceTests
{
    [Fact]
    public void CreateToken_ProducesSignedTokenWithUserClaims()
    {
        const string signingKey = "unit-test-signing-key-with-at-least-32-bytes";
        var options = new JwtOptions
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            SigningKey = signingKey,
            AccessTokenMinutes = 30
        };
        var service = new JwtAccessTokenService(options);

        var response = service.CreateToken(new AuthenticatedUserDto(42, "user@example.test"));
        var tokenHandler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };
        var principal = tokenHandler.ValidateToken(
            response.AccessToken,
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = options.Issuer,
                ValidateAudience = true,
                ValidAudience = options.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            },
            out _);

        Assert.Equal("42", principal.FindFirstValue(JwtRegisteredClaimNames.Sub));
        Assert.Equal("user@example.test", principal.FindFirstValue(JwtRegisteredClaimNames.Email));
        Assert.Equal("Bearer", response.TokenType);
        Assert.True(response.ExpiresAtUtc > DateTime.UtcNow);
    }
}
