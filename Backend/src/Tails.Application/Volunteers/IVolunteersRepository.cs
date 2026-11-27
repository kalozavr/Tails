using Tails.Domain.Volunteers;

namespace Tails.Application.Volunteers;

public interface IVolunteersRepository
{
    Task<Volunteer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}