namespace NetflixWatchLists.Domain.Entities;

public sealed class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
}
