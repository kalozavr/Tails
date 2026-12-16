using FluentValidation;
using Tails.API.Contracts;
using Tails.Domain.Volunteers;

namespace Tails.API.Validation;

public class MovePetPositionRequestValidator : AbstractValidator<MovePetPositionRequest>
{
    public MovePetPositionRequestValidator()
    {
        RuleFor(x => x.Position)
            .GreaterThanOrEqualTo(Volunteer.FirstPetPosition)
            .WithError(
                "pet.position.invalid",
                "Pet position must be at least 1",
                nameof(MovePetPositionRequest.Position));
    }
}
