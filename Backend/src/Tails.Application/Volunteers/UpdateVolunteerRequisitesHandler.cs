using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class UpdateVolunteerRequisitesHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<UpdateVolunteerRequisitesHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        Guid volunteerId,
        IReadOnlyList<RequisiteItem> requisites,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdAsync(volunteerId, cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var requisiteList = new List<Requisite>();
        foreach (var item in requisites)
        {
            var created = Requisite.Create(item.Name, item.Description);
            if (created.IsFailure)
                return created.Error;

            requisiteList.Add(created.Value);
        }

        var updateResult = volunteer.UpdateRequisites(requisiteList);
        if (updateResult.IsFailure)
            return updateResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Volunteer {VolunteerId} requisites were updated successfully",
            volunteerId);

        return UnitResult.Success<Error>();
    }
}