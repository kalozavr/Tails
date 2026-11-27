using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class HardDeleteVolunteerHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<HardDeleteVolunteerHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(Guid volunteerId, CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            volunteerId,
            includeDeleted: true,
            cancellationToken);

        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var hardDeleteResult = volunteer.HardDelete();
        if (hardDeleteResult.IsFailure)
            return hardDeleteResult.Error;

        await volunteersRepository.HardDeleteAsync(volunteer, cancellationToken);

        logger.LogInformation(
            "Volunteer {VolunteerId} was hard deleted from the database",
            volunteerId);

        return UnitResult.Success<Error>();
    }
}