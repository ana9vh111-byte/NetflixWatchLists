using NetflixWatchLists.Domain.Entities;

namespace NetflixWatchLists.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
