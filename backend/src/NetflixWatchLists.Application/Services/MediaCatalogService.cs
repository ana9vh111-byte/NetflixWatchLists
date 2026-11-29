using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;

namespace NetflixWatchLists.Application.Services;

public sealed class MediaCatalogService(IMediaCatalogRepository repository) : IMediaCatalogService
{
    public async Task<IReadOnlyList<MediaItemSummaryDto>> SearchAsync(
        CatalogSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var normalizedCriteria = criteria with
        {
            Title = string.IsNullOrWhiteSpace(criteria.Title) ? null : criteria.Title.Trim()
        };

        if (normalizedCriteria.Title?.Length > 200)
        {
            throw new ApplicationValidationException("Title filter cannot exceed 200 characters.");
        }

        if (normalizedCriteria.GenreId is <= 0)
        {
            throw new ApplicationValidationException("Genre ID must be greater than zero.");
        }

        if (normalizedCriteria.ReleaseYear is < 1888 or > 2100)
        {
            throw new ApplicationValidationException("Release year must be between 1888 and 2100.");
        }

        var items = await repository.SearchAsync(normalizedCriteria, cancellationToken);
        return items.Select(MediaItemDtoMapper.ToSummary).ToArray();
    }

    public async Task<MediaItemDetailsDto> GetByIdAsync(
        int mediaItemId,
        CancellationToken cancellationToken = default)
    {
        if (mediaItemId <= 0)
        {
            throw new ApplicationValidationException("Media item ID must be greater than zero.");
        }

        var item = await repository.GetByIdAsync(mediaItemId, cancellationToken);
        return item is null
            ? throw new NotFoundException($"Media item {mediaItemId} was not found.")
            : MediaItemDtoMapper.ToDetails(item);
    }

    public async Task<IReadOnlyList<GenreDto>> GetGenresAsync(
        CancellationToken cancellationToken = default)
    {
        var genres = await repository.GetGenresAsync(cancellationToken);
        return genres.Select(genre => new GenreDto(genre.Id, genre.Name)).ToArray();
    }
}
