using Microsoft.EntityFrameworkCore;
using Tails.Application.Volunteers;
using Tails.Domain.Volunteers;

namespace Tails.Infrastructure.Repositories;

public class VolunteersRepository(ApplicationDbContext dbContext) : IVolunteersRepository
{
    public async Task<Volunteer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.volunteers
            .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, cancellationToken);

    public async Task<Volunteer?> GetByIdWithPetsAsync(
        Guid id,
        bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.volunteers
            .Include(v => v.Pets)
            .AsQueryable();

        if (!includeDeleted)
            query = query.Where(v => !v.IsDeleted);

        return await query.FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task HardDeleteAsync(Volunteer volunteer, CancellationToken cancellationToken = default)
    {
        dbContext.volunteers.Remove(volunteer);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}