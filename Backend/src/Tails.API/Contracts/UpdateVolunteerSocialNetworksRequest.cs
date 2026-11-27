namespace Tails.API.Contracts;

public record SocialNetworkRequest(string Name, string Link);

public record UpdateVolunteerSocialNetworksRequest(
    IReadOnlyList<SocialNetworkRequest> SocialNetworks);