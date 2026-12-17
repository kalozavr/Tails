using Tails.Application.Volunteers;

namespace Tails.API.Contracts;

public record SocialNetworkRequest(string Name, string Link);

public record UpdateVolunteerSocialNetworksRequest(
    IReadOnlyList<SocialNetworkRequest> SocialNetworks)
{
    public UpdateVolunteerSocialNetworksCommand ToCommand(Guid volunteerId) =>
        new(
            volunteerId,
            (SocialNetworks ?? []).Select(network => new SocialNetworkItem(network.Name, network.Link)).ToList());
}