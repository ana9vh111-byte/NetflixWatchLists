using Microsoft.EntityFrameworkCore;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Infrastructure.Persistence.Repositories;

public sealed class EfWatchlistRepository(AppDbContext dbContext) : IWatchlistRepository
{
    public async Task<IReadOnlyList<Watchlist>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        await dbContext.Watchlists
            .AsNoTracking()
            .Where(watchlist => watchlist.UserId == userId)
            .Include(watchlist => watchlist.Items)
            .OrderBy(watchlist => watchlist.Name)
            .ToListAsync(cancellationToken);

    public Task<Watchlist?> GetByIdForUserAsync(
        int userId,
        int watchlistId,
        CancellationToken cancellationToken = default) =>
        dbContext.Watchlists
            .AsNoTracking()
            .Where(watchlist => watchlist.UserId == userId && watchlist.Id == watchlistId)
            .Include(watchlist => watchlist.Items)
            .ThenInclude(item => item.MediaItem)
            .ThenInclude(mediaItem => mediaItem.Genres)
            .ThenInclude(mediaItemGenre => mediaItemGenre.Genre)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<Watchlist?> GetByNameForUserAsync(
        int userId,
        string name,
        CancellationToken cancellationToken = default) =>
        dbContext.Watchlists
            .AsNoTracking()
            .SingleOrDefaultAsync(
                watchlist => watchlist.UserId == userId && watchlist.Name == name,
                cancellationToken);

    public async Task AddAsync(Watchlist watchlist, CancellationToken cancellationToken = default)
    {
        dbContext.Watchlists.Add(watchlist);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddItemAsync(WatchlistItem item, CancellationToken cancellationToken = default)
    {
        dbContext.WatchlistItems.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveItemAsync(
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default)
    {
        var item = new WatchlistItem
        {
            WatchlistId = watchlistId,
            MediaItemId = mediaItemId
        };

        dbContext.WatchlistItems.Attach(item);
        dbContext.WatchlistItems.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
