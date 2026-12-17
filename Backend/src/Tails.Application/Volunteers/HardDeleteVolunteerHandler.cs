using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class HardDeleteVolunteerHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<HardDeleteVolunteerHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        HardDeleteVolunteerCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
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
            command.VolunteerId);

        return UnitResult.Success<Error>();
    }
}