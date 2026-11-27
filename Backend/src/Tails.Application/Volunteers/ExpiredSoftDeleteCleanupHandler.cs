using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tails.Application.Options;

namespace Tails.Application.Volunteers;

public class ExpiredSoftDeleteCleanupHandler(
    ISoftDeleteCleanupRepository softDeleteCleanupRepository,
    IOptions<SoftDeleteOptions> softDeleteOptions,
    ILogger<ExpiredSoftDeleteCleanupHandler> logger)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var retentionDays = softDeleteOptions.Value.RetentionDays;
        var deletedBeforeUtc = DateTime.UtcNow.AddDays(-retentionDays);

        var expiredVolunteers = await softDeleteCleanupRepository.GetExpiredSoftDeletedVolunteersAsync(
            deletedBeforeUtc,
            cancellationToken);

        foreach (var volunteer in expiredVolunteers)
        {
            if (volunteer.HardDelete().IsFailure)
                continue;

            await softDeleteCleanupRepository.HardDeleteVolunteerAsync(volunteer, cancellationToken);
            logger.LogInformation(
                "Volunteer {VolunteerId} was permanently removed after {RetentionDays} days retention",
                volunteer.Id,
                retentionDays);
        }

        var expiredPets = await softDeleteCleanupRepository.GetExpiredSoftDeletedPetsAsync(
            deletedBeforeUtc,
            cancellationToken);

        foreach (var pet in expiredPets)
        {
            if (pet.HardDelete().IsFailure)
                continue;

            await softDeleteCleanupRepository.HardDeletePetAsync(pet, cancellationToken);
            logger.LogInformation(
                "Pet {PetId} was permanently removed after {RetentionDays} days retention",
                pet.Id,
                retentionDays);
        }
    }
}