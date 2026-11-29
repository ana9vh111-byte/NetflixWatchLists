namespace NetflixWatchLists.Domain.Entities;

public sealed class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<MediaItemGenre> MediaItems { get; set; } = new List<MediaItemGenre>();
}
