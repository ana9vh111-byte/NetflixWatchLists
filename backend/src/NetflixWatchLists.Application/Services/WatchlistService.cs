using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Exceptions;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Services;

public sealed class WatchlistService(
    IWatchlistRepository watchlistRepository,
    IMediaCatalogRepository mediaCatalogRepository) : IWatchlistService
{
    public async Task<IReadOnlyList<WatchlistSummaryDto>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        var watchlists = await watchlistRepository.GetForUserAsync(userId, cancellationToken);
        return watchlists.Select(ToSummary).ToArray();
    }

    public async Task<WatchlistDetailsDto> GetByIdForUserAsync(
        int userId,
        int watchlistId,
        CancellationToken cancellationToken = default)
    {
        ValidateIds(userId, watchlistId);

        var watchlist = await GetOwnedWatchlistAsync(userId, watchlistId, cancellationToken);
        return new WatchlistDetailsDto(
            watchlist.Id,
            watchlist.Name,
            watchlist.CreatedAtUtc,
            watchlist.Items
                .Select(item => MediaItemDtoMapper.ToSummary(item.MediaItem))
                .ToArray());
    }

    public async Task<WatchlistSummaryDto> CreateAsync(
        int userId,
        CreateWatchlistRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ArgumentNullException.ThrowIfNull(request);

        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ApplicationValidationException("Watchlist name is required.");
        }

        if (name.Length > 100)
        {
            throw new ApplicationValidationException("Watchlist name cannot exceed 100 characters.");
        }

        if (await watchlistRepository.GetByNameForUserAsync(userId, name, cancellationToken) is not null)
        {
            throw new ConflictException("A watchlist with this name already exists for the user.");
        }

        var watchlist = new Watchlist
        {
            UserId = userId,
            Name = name,
            CreatedAtUtc = DateTime.UtcNow
        };

        await watchlistRepository.AddAsync(watchlist, cancellationToken);
        return ToSummary(watchlist);
    }

    public async Task AddMediaItemAsync(
        int userId,
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default)
    {
        ValidateIds(userId, watchlistId, mediaItemId);

        var watchlist = await GetOwnedWatchlistAsync(userId, watchlistId, cancellationToken);

        if (watchlist.Items.Any(item => item.MediaItemId == mediaItemId))
        {
            throw new ConflictException("This media item is already in the watchlist.");
        }

        if (await mediaCatalogRepository.GetByIdAsync(mediaItemId, cancellationToken) is null)
        {
            throw new NotFoundException($"Media item {mediaItemId} was not found.");
        }

        await watchlistRepository.AddItemAsync(
            new WatchlistItem
            {
                WatchlistId = watchlist.Id,
                MediaItemId = mediaItemId,
                AddedAtUtc = DateTime.UtcNow
            },
            cancellationToken);
    }

    public async Task RemoveMediaItemAsync(
        int userId,
        int watchlistId,
        int mediaItemId,
        CancellationToken cancellationToken = default)
    {
        ValidateIds(userId, watchlistId, mediaItemId);

        var watchlist = await GetOwnedWatchlistAsync(userId, watchlistId, cancellationToken);
        if (!watchlist.Items.Any(item => item.MediaItemId == mediaItemId))
        {
            throw new NotFoundException("The media item was not found in this watchlist.");
        }

        await watchlistRepository.RemoveItemAsync(watchlistId, mediaItemId, cancellationToken);
    }

    private async Task<Watchlist> GetOwnedWatchlistAsync(
        int userId,
        int watchlistId,
        CancellationToken cancellationToken)
    {
        return await watchlistRepository.GetByIdForUserAsync(userId, watchlistId, cancellationToken)
            ?? throw new NotFoundException($"Watchlist {watchlistId} was not found.");
    }

    private static WatchlistSummaryDto ToSummary(Watchlist watchlist) =>
        new(watchlist.Id, watchlist.Name, watchlist.CreatedAtUtc, watchlist.Items.Count);

    private static void ValidateUserId(int userId)
    {
        if (userId <= 0)
        {
            throw new ApplicationValidationException("User ID must be greater than zero.");
        }
    }

    private static void ValidateIds(int userId, int watchlistId, int? mediaItemId = null)
    {
        ValidateUserId(userId);

        if (watchlistId <= 0 || mediaItemId is <= 0)
        {
            throw new ApplicationValidationException("Resource IDs must be greater than zero.");
        }
    }
}
