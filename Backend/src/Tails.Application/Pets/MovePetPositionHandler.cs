using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Application.Volunteers;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class MovePetPositionHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<MovePetPositionHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        MovePetPositionCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);

        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var moveResult = volunteer.MovePetPosition(command.PetId, command.Position);
        if (moveResult.IsFailure)
            return moveResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Pet {PetId} of volunteer {VolunteerId} was moved to position {Position}",
            command.PetId,
            command.VolunteerId,
            command.Position);

        return UnitResult.Success<Error>();
    }
}
