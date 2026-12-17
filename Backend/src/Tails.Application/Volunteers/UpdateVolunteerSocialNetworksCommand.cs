namespace Tails.Application.Volunteers;

public record UpdateVolunteerSocialNetworksCommand(
    Guid VolunteerId,
    IReadOnlyList<SocialNetworkItem> SocialNetworks);
