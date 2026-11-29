using Microsoft.EntityFrameworkCore;
using NetflixWatchLists.Application.Interfaces;
using NetflixWatchLists.Domain.Entities;
using NetflixWatchLists.Infrastructure.Persistence;

namespace NetflixWatchLists.Infrastructure.Persistence.Repositories;

public sealed class EfUserRepository(AppDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);
}
