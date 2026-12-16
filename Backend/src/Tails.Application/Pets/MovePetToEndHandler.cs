using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Application.Volunteers;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class MovePetToEndHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<MovePetToEndHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        Guid volunteerId,
        Guid petId,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            volunteerId,
            cancellationToken: cancellationToken);

        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var moveResult = volunteer.MovePetToEnd(petId);
        if (moveResult.IsFailure)
            return moveResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Pet {PetId} of volunteer {VolunteerId} was moved to the end",
            petId,
            volunteerId);

        return UnitResult.Success<Error>();
    }
}
