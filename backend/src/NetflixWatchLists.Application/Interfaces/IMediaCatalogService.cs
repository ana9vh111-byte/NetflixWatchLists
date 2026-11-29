using NetflixWatchLists.Application.DTOs;

namespace NetflixWatchLists.Application.Interfaces;

public interface IMediaCatalogService
{
    Task<IReadOnlyList<MediaItemSummaryDto>> SearchAsync(
        CatalogSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<MediaItemDetailsDto> GetByIdAsync(
        int mediaItemId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GenreDto>> GetGenresAsync(CancellationToken cancellationToken = default);
}
