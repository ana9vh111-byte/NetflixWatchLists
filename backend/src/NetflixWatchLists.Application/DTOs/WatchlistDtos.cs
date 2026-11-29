namespace NetflixWatchLists.Application.DTOs;

public sealed record CreateWatchlistRequest(string Name);

public sealed record WatchlistSummaryDto(
    int Id,
    string Name,
    DateTime CreatedAtUtc,
    int ItemCount);

public sealed record WatchlistDetailsDto(
    int Id,
    string Name,
    DateTime CreatedAtUtc,
    IReadOnlyList<MediaItemSummaryDto> Items);
