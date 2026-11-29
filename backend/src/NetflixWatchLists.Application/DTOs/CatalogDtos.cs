using NetflixWatchLists.Domain.Enums;

namespace NetflixWatchLists.Application.DTOs;

public sealed record CatalogSearchCriteria(
    string? Title = null,
    MediaType? Type = null,
    int? GenreId = null,
    int? ReleaseYear = null);

public sealed record GenreDto(int Id, string Name);

public sealed record MediaItemSummaryDto(
    int Id,
    string Title,
    MediaType Type,
    int? ReleaseYear,
    IReadOnlyList<string> Genres);

public sealed record MediaItemDetailsDto(
    int Id,
    string Title,
    string? Synopsis,
    MediaType Type,
    int? ReleaseYear,
    IReadOnlyList<GenreDto> Genres);
