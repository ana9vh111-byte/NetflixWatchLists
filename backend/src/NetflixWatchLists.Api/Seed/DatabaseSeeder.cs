using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NetflixWatchLists.Domain.Entities;
using NetflixWatchLists.Domain.Enums;
using NetflixWatchLists.Infrastructure.Persistence;

namespace NetflixWatchLists.Api.Seed;

public sealed class DatabaseSeeder(
    AppDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    private static readonly string[] GenreNames =
    [
        "Action",
        "Adventure",
        "Animation",
        "Comedy",
        "Crime",
        "Documentary",
        "Drama",
        "Family",
        "Fantasy",
        "Mystery",
        "Science Fiction",
        "Thriller"
    ];

    private static readonly MediaSeed[] Catalog =
    [
        new("Stranger Things", "Un grupo de amigos investiga sucesos inexplicables en su ciudad.", MediaType.Series, 2016, ["Drama", "Science Fiction"]),
        new("Dark", "La desaparición de un niño revela conexiones entre varias familias.", MediaType.Series, 2017, ["Mystery", "Science Fiction", "Thriller"]),
        new("Black Mirror", "Historias independientes sobre tecnología y sus efectos en la sociedad.", MediaType.Series, 2011, ["Drama", "Science Fiction"]),
        new("Arcane", "Dos hermanas quedan enfrentadas en medio de un conflicto entre ciudades.", MediaType.Series, 2021, ["Animation", "Fantasy", "Action"]),
        new("The Crown", "Un drama histórico sobre la monarquía británica y sus protagonistas.", MediaType.Series, 2016, ["Drama"]),
        new("Our Planet", "Una serie documental sobre hábitats y vida salvaje del planeta.", MediaType.Series, 2019, ["Documentary"]),
        new("Extraction", "Un mercenario recibe una misión de rescate de alto riesgo.", MediaType.Movie, 2020, ["Action", "Thriller"]),
        new("Enola Holmes", "Una joven detective emprende la búsqueda de su madre desaparecida.", MediaType.Movie, 2020, ["Adventure", "Mystery"]),
        new("Klaus", "Un cartero y un fabricante de juguetes transforman una comunidad.", MediaType.Movie, 2019, ["Animation", "Family", "Fantasy"]),
        new("The Adam Project", "Un piloto viaja en el tiempo y busca la ayuda de su yo más joven.", MediaType.Movie, 2022, ["Adventure", "Science Fiction"]),
        new("The Irishman", "Un veterano recuerda su vida vinculada al crimen organizado.", MediaType.Movie, 2019, ["Crime", "Drama"]),
        new("Bird Box", "Una mujer intenta proteger a dos niños durante un viaje peligroso.", MediaType.Movie, 2018, ["Drama", "Thriller"]),
        new("The Mitchells vs. the Machines", "Una familia debe colaborar cuando una tecnología descontrolada amenaza el mundo.", MediaType.Movie, 2021, ["Animation", "Comedy", "Family"])
    ];

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await dbContext.Users.AnyAsync(cancellationToken)
            || await dbContext.Genres.AnyAsync(cancellationToken)
            || await dbContext.MediaItems.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Development seed skipped because the database already contains application data.");
            return;
        }

        var genres = GenreNames.ToDictionary(
            name => name,
            name => new Genre { Name = name },
            StringComparer.Ordinal);

        var mediaItems = Catalog.Select(seed => new MediaItem
        {
            Title = seed.Title,
            Synopsis = seed.Synopsis,
            Type = seed.Type,
            ReleaseYear = seed.ReleaseYear,
            Genres = seed.Genres
                .Select(name => new MediaItemGenre { Genre = genres[name] })
                .ToList()
        }).ToArray();

        var demoUser = CreateUser("demo@watchlists.local", "Demo123!");
        var secondUser = CreateUser("maria@watchlists.local", "Demo123!");
        var addedAtUtc = DateTime.UtcNow;

        var scienceFictionList = new Watchlist
        {
            Name = "Ciencia ficción",
            User = demoUser,
            CreatedAtUtc = addedAtUtc
        };
        AddItems(scienceFictionList, mediaItems, addedAtUtc, "Stranger Things", "Dark", "Black Mirror", "The Adam Project");

        var weekendList = new Watchlist
        {
            Name = "Para el fin de semana",
            User = secondUser,
            CreatedAtUtc = addedAtUtc
        };
        AddItems(weekendList, mediaItems, addedAtUtc, "Arcane", "Klaus", "Enola Holmes", "The Mitchells vs. the Machines");

        dbContext.Genres.AddRange(genres.Values);
        dbContext.MediaItems.AddRange(mediaItems);
        dbContext.Users.AddRange(demoUser, secondUser);
        dbContext.Watchlists.AddRange(scienceFictionList, weekendList);

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seeded {UserCount} demo users, {GenreCount} genres, {MediaCount} media items and {WatchlistCount} watchlists.",
            2,
            genres.Count,
            mediaItems.Length,
            2);
    }

    private User CreateUser(string email, string password)
    {
        var user = new User { Email = email, PasswordHash = string.Empty };
        user.PasswordHash = passwordHasher.HashPassword(user, password);
        return user;
    }

    private static void AddItems(
        Watchlist watchlist,
        IReadOnlyCollection<MediaItem> mediaItems,
        DateTime addedAtUtc,
        params string[] titles)
    {
        foreach (var title in titles)
        {
            var mediaItem = mediaItems.Single(item => item.Title == title);
            watchlist.Items.Add(new WatchlistItem
            {
                Watchlist = watchlist,
                MediaItem = mediaItem,
                AddedAtUtc = addedAtUtc
            });
        }
    }

    private sealed record MediaSeed(
        string Title,
        string Synopsis,
        MediaType Type,
        int ReleaseYear,
        string[] Genres);
}
