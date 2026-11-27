using Microsoft.EntityFrameworkCore;
using Tails.Application.Volunteers;
using Tails.Domain.Volunteers;

namespace Tails.Infrastructure.Repositories;

public class VolunteersRepository(ApplicationDbContext dbContext) : IVolunteersRepository
{
    public async Task<Volunteer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.volunteers.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}