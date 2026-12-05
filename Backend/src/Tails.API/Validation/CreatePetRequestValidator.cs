using FluentValidation;
using Tails.API.Contracts;
using Tails.Domain.Shared;

namespace Tails.API.Validation;

public class CreatePetRequestValidator : AbstractValidator<CreatePetRequest>
{
    public CreatePetRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithError("pet.name.invalid", "Pet name is required");

        RuleFor(x => x.SpeciesId)
            .NotEmpty()
            .WithError("pet.species.empty", "Species id cannot be empty");

        RuleFor(x => x.BreedId)
            .NotEmpty()
            .WithError("pet.breed.empty", "Breed id cannot be empty");

        RuleFor(x => x.OwnerPhoneNumber)
            .Must(phone => PhoneNumber.Create(phone).IsSuccess)
            .WithError("phone.invalid", "Phone number format is invalid", nameof(CreatePetRequest.OwnerPhoneNumber));

        RuleFor(x => x.AddressCity)
            .NotEmpty()
            .WithError("address.city.invalid", "City is required");

        RuleFor(x => x.AddressStreet)
            .NotEmpty()
            .WithError("address.street.invalid", "Street is required");

        RuleFor(x => x.AddressHouse)
            .NotEmpty()
            .WithError("address.house.invalid", "House is required");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithError("pet.status.invalid", "Pet status is invalid");

        When(x => x.Weight.HasValue || x.Height.HasValue, () =>
        {
            RuleFor(x => x.Weight)
                .NotNull()
                .GreaterThan(0)
                .WithError("pet.weight.invalid", "Weight must be greater than zero");

            RuleFor(x => x.Height)
                .NotNull()
                .GreaterThan(0)
                .WithError("pet.height.invalid", "Height must be greater than zero");
        });

        RuleForEach(x => x.Requisites).ChildRules(requisite =>
        {
            requisite.RuleFor(x => x.Name)
                .NotEmpty()
                .WithError("requisite.name.empty", "Requisite name cannot be empty");

            requisite.RuleFor(x => x.Description)
                .NotEmpty()
                .WithError("requisite.description.empty", "Requisite description cannot be empty");
        });
    }
}