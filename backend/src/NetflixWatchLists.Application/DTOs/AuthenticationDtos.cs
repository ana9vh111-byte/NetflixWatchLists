namespace NetflixWatchLists.Application.DTOs;

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthenticatedUserDto(int UserId, string Email);
