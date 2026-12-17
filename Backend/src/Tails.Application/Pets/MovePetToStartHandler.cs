using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Application.Volunteers;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class MovePetToStartHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<MovePetToStartHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        MovePetToStartCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);

        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var moveResult = volunteer.MovePetToStart(command.PetId);
        if (moveResult.IsFailure)
            return moveResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Pet {PetId} of volunteer {VolunteerId} was moved to the start",
            command.PetId,
            command.VolunteerId);

        return UnitResult.Success<Error>();
    }
}
