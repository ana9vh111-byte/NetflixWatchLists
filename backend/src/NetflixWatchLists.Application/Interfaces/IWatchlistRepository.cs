using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Interfaces;

public interface IWatchlistRepository
{
    Task<IReadOnlyList<Watchlist>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<Watchlist?> GetByIdForUserAsync(
        int userId,
        int watchlistId,
        CancellationToken cancellationToken = default);

    Task<Watchlist?> GetByNameForUserAsync(
        int userId,
        string name,
        CancellationToken cancellationToken = default);

    Task AddAsync(Watchlist watchlist, CancellationToken cancellationToken = default);

    Task AddItemAsync(WatchlistItem item, CancellationToken cancellationToken = default);

    Task RemoveItemAsync(
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default);
}
