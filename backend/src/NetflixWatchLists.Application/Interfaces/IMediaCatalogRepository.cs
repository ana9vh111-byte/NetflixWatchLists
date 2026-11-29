using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Interfaces;

public interface IMediaCatalogRepository
{
    Task<IReadOnlyList<MediaItem>> SearchAsync(
        CatalogSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<MediaItem?> GetByIdAsync(int mediaItemId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default);
}
