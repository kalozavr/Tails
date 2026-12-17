using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class DeleteVolunteerHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<DeleteVolunteerHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        DeleteVolunteerCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var deleteResult = volunteer.Delete();
        if (deleteResult.IsFailure)
            return deleteResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Volunteer {VolunteerId} was soft deleted successfully",
            command.VolunteerId);

        return UnitResult.Success<Error>();
    }
}