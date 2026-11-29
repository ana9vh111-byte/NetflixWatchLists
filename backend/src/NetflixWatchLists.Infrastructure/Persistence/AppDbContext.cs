using Microsoft.EntityFrameworkCore;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
    public DbSet<MediaItemGenre> MediaItemGenres => Set<MediaItemGenre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Email)
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(x => x.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Watchlist>(entity =>
        {
            entity.ToTable("Watchlists");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => new { x.UserId, x.Name }).IsUnique();

            entity.HasOne(x => x.User)
                .WithMany(x => x.Watchlists)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MediaItem>(entity =>
        {
            entity.ToTable("MediaItems", table =>
                table.HasCheckConstraint(
                    "CK_MediaItems_ReleaseYear",
                    "`ReleaseYear` IS NULL OR (`ReleaseYear` BETWEEN 1888 AND 2100)"));
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Synopsis)
                .HasMaxLength(2000);

            entity.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(x => x.Title);
            entity.HasIndex(x => new { x.Type, x.ReleaseYear });
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(80)
                .IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<WatchlistItem>(entity =>
        {
            entity.ToTable("WatchlistItems");
            entity.HasKey(x => new { x.WatchlistId, x.MediaItemId });
            entity.Property(x => x.AddedAtUtc).IsRequired();

            entity.HasOne(x => x.Watchlist)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.WatchlistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.MediaItem)
                .WithMany(x => x.WatchlistItems)
                .HasForeignKey(x => x.MediaItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MediaItemGenre>(entity =>
        {
            entity.ToTable("MediaItemGenres");
            entity.HasKey(x => new { x.MediaItemId, x.GenreId });

            entity.HasOne(x => x.MediaItem)
                .WithMany(x => x.Genres)
                .HasForeignKey(x => x.MediaItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Genre)
                .WithMany(x => x.MediaItems)
                .HasForeignKey(x => x.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
