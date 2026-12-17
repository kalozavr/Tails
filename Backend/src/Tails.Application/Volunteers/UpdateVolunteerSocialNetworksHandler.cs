using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Domain.Shared;

namespace Tails.Application.Volunteers;

public class UpdateVolunteerSocialNetworksHandler(
    IVolunteersRepository volunteersRepository,
    ILogger<UpdateVolunteerSocialNetworksHandler> logger)
{
    public async Task<UnitResult<Error>> HandleAsync(
        UpdateVolunteerSocialNetworksCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdAsync(command.VolunteerId, cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var networks = new List<SocialNetwork>();
        foreach (var item in command.SocialNetworks)
        {
            var created = SocialNetwork.Create(item.Name, item.Link);
            if (created.IsFailure)
                return created.Error;

            networks.Add(created.Value);
        }

        var updateResult = volunteer.UpdateSocialNetworks(networks);
        if (updateResult.IsFailure)
            return updateResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Volunteer {VolunteerId} social networks were updated successfully",
            command.VolunteerId);

        return UnitResult.Success<Error>();
    }
}