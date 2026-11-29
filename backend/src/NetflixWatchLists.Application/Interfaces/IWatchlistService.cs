using NetflixWatchLists.Application.DTOs;

namespace NetflixWatchLists.Application.Interfaces;

public interface IWatchlistService
{
    Task<IReadOnlyList<WatchlistSummaryDto>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<WatchlistDetailsDto> GetByIdForUserAsync(
        int userId,
        int watchlistId,
        CancellationToken cancellationToken = default);

    Task<WatchlistSummaryDto> CreateAsync(
        int userId,
        CreateWatchlistRequest request,
        CancellationToken cancellationToken = default);

    Task AddMediaItemAsync(
        int userId,
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default);

    Task RemoveMediaItemAsync(
        int userId,
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default);
}
