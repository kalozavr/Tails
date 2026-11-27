using Tails.Domain.Pets;
using Tails.Domain.Volunteers;

namespace Tails.Application.Volunteers;

public interface ISoftDeleteCleanupRepository
{
    Task<IReadOnlyList<Volunteer>> GetExpiredSoftDeletedVolunteersAsync(
        DateTime deletedBeforeUtc,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Pet>> GetExpiredSoftDeletedPetsAsync(
        DateTime deletedBeforeUtc,
        CancellationToken cancellationToken = default);

    Task HardDeleteVolunteerAsync(Volunteer volunteer, CancellationToken cancellationToken = default);
    Task HardDeletePetAsync(Pet pet, CancellationToken cancellationToken = default);
}