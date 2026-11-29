namespace NetflixWatchLists.Domain.Entities;

public sealed class MediaItemGenre
{
    public int MediaItemId { get; set; }
    public int GenreId { get; set; }

    public MediaItem MediaItem { get; set; } = null!;
    public Genre Genre { get; set; } = null!;
}
