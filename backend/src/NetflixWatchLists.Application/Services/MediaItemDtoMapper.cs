using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Services;

internal static class MediaItemDtoMapper
{
    public static MediaItemSummaryDto ToSummary(MediaItem item) =>
        new(
            item.Id,
            item.Title,
            item.Type,
            item.ReleaseYear,
            item.Genres
                .Select(mediaItemGenre => mediaItemGenre.Genre.Name)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray());

    public static MediaItemDetailsDto ToDetails(MediaItem item) =>
        new(
            item.Id,
            item.Title,
            item.Synopsis,
            item.Type,
            item.ReleaseYear,
            item.Genres
                .Select(mediaItemGenre => new GenreDto(
                    mediaItemGenre.Genre.Id,
                    mediaItemGenre.Genre.Name))
                .OrderBy(genre => genre.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray());
}
