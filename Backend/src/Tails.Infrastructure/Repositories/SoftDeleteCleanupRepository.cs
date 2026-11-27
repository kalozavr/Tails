using Microsoft.EntityFrameworkCore;
using Tails.Application.Volunteers;
using Tails.Domain.Pets;
using Tails.Domain.Volunteers;

namespace Tails.Infrastructure.Repositories;

public class SoftDeleteCleanupRepository(ApplicationDbContext dbContext) : ISoftDeleteCleanupRepository
{
    public async Task<IReadOnlyList<Volunteer>> GetExpiredSoftDeletedVolunteersAsync(
        DateTime deletedBeforeUtc,
        CancellationToken cancellationToken = default) =>
        await dbContext.volunteers
            .Where(v => v.IsDeleted && v.DeletionDate != null && v.DeletionDate < deletedBeforeUtc)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Pet>> GetExpiredSoftDeletedPetsAsync(
        DateTime deletedBeforeUtc,
        CancellationToken cancellationToken = default) =>
        await dbContext.pets
            .Where(p => p.IsDeleted && p.DeletionDate != null && p.DeletionDate < deletedBeforeUtc)
            .ToListAsync(cancellationToken);

    public async Task HardDeleteVolunteerAsync(Volunteer volunteer, CancellationToken cancellationToken = default)
    {
        dbContext.volunteers.Remove(volunteer);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task HardDeletePetAsync(Pet pet, CancellationToken cancellationToken = default)
    {
        dbContext.pets.Remove(pet);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}