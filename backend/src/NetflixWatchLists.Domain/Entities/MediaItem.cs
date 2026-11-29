using NetflixWatchLists.Domain.Enums;

namespace NetflixWatchLists.Domain.Entities;

public sealed class MediaItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Synopsis { get; set; }
    public MediaType Type { get; set; }
    public int? ReleaseYear { get; set; }

    public ICollection<WatchlistItem> WatchlistItems { get; set; } = new List<WatchlistItem>();
    public ICollection<MediaItemGenre> Genres { get; set; } = new List<MediaItemGenre>();
}
