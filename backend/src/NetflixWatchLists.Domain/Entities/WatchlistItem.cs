namespace NetflixWatchLists.Domain.Entities;

public sealed class WatchlistItem
{
    public int WatchlistId { get; set; }
    public int MediaItemId { get; set; }
    public DateTime AddedAtUtc { get; set; }

    public Watchlist Watchlist { get; set; } = null!;
    public MediaItem MediaItem { get; set; } = null!;
}
