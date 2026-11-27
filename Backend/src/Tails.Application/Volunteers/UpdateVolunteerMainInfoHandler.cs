using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class UpdateVolunteerMainInfoHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<UpdateVolunteerMainInfoHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        Guid volunteerId,
        UpdateVolunteerMainInfoCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdAsync(volunteerId, cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var phoneNumber = PhoneNumber.Create(command.PhoneNumber);
        if (phoneNumber.IsFailure)
            return phoneNumber.Error;

        var updateResult = volunteer.UpdateMainInfo(
            command.FullName,
            command.Email,
            command.Description,
            phoneNumber.Value,
            command.ExperienceYears);

        if (updateResult.IsFailure)
            return updateResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Volunteer {VolunteerId} main info was updated successfully",
            volunteerId);

        return UnitResult.Success<Error>();
    }
}