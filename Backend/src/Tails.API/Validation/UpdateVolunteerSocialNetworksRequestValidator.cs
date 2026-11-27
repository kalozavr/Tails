using FluentValidation;
using Tails.API.Contracts;

namespace Tails.API.Validation;

public class UpdateVolunteerSocialNetworksRequestValidator : AbstractValidator<UpdateVolunteerSocialNetworksRequest>
{
    public UpdateVolunteerSocialNetworksRequestValidator()
    {
        RuleForEach(x => x.SocialNetworks).ChildRules(network =>
        {
            network.RuleFor(x => x.Name)
                .NotEmpty()
                .WithError("socialnetwork.name.empty", "Social network name cannot be empty");

            network.RuleFor(x => x.Link)
                .NotEmpty()
                .WithError("socialnetwork.link.empty", "Social network link cannot be empty");
        });
    }
}