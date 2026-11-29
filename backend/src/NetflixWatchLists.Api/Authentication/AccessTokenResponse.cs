namespace NetflixWatchLists.Api.Authentication;

public sealed record AccessTokenResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc);
