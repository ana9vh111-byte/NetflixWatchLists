using Microsoft.EntityFrameworkCore;
using NetflixWatchLists.Application.DTOs;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Infrastructure.Persistence.Repositories;

public sealed class EfMediaCatalogRepository(AppDbContext dbContext) : IMediaCatalogRepository
{
    public async Task<IReadOnlyList<MediaItem>> SearchAsync(
        CatalogSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.MediaItems
            .AsNoTracking()
            .Include(item => item.Genres)
            .ThenInclude(mediaItemGenre => mediaItemGenre.Genre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(criteria.Title))
        {
            query = query.Where(item => item.Title.Contains(criteria.Title));
        }

        if (criteria.Type.HasValue)
        {
            query = query.Where(item => item.Type == criteria.Type.Value);
        }

        if (criteria.GenreId.HasValue)
        {
            query = query.Where(item =>
                item.Genres.Any(mediaItemGenre => mediaItemGenre.GenreId == criteria.GenreId.Value));
        }

        if (criteria.ReleaseYear.HasValue)
        {
            query = query.Where(item => item.ReleaseYear == criteria.ReleaseYear.Value);
        }

        return await query
            .OrderBy(item => item.Title)
            .ThenBy(item => item.ReleaseYear)
            .ToListAsync(cancellationToken);
    }

    public Task<MediaItem?> GetByIdAsync(
        int mediaItemId,
        CancellationToken cancellationToken = default) =>
        dbContext.MediaItems
            .AsNoTracking()
            .Include(item => item.Genres)
            .ThenInclude(mediaItemGenre => mediaItemGenre.Genre)
            .SingleOrDefaultAsync(item => item.Id == mediaItemId, cancellationToken);

    public async Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Genres
            .AsNoTracking()
            .OrderBy(genre => genre.Name)
            .ToListAsync(cancellationToken);
}
