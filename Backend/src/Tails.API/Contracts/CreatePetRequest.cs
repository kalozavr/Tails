using Tails.Application.Pets;
using Tails.Domain.Pets;

namespace Tails.API.Contracts;

public record RequisiteRequestDto(string Name, string Description);

public record CreatePetRequest(
    string Name,
    Guid SpeciesId,
    Guid BreedId,
    string OwnerPhoneNumber,
    string AddressCity,
    string AddressStreet,
    string AddressHouse,
    string Description,
    string Color,
    string HealthInfo,
    double? Weight,
    double? Height,
    DateTime? DateOfBirth,
    bool IsNeutered,
    bool IsVaccinated,
    PetStatus Status,
    IReadOnlyList<RequisiteRequestDto> Requisites)
{
    public CreatePetCommand ToCommand(Guid volunteerId) =>
        new(
            volunteerId,
            Guid.NewGuid(),
            Name,
            SpeciesId,
            BreedId,
            OwnerPhoneNumber,
            AddressCity,
            AddressStreet,
            AddressHouse,
            Description,
            Color,
            HealthInfo,
            Weight,
            Height,
            DateOfBirth,
            IsNeutered,
            IsVaccinated,
            Status,
            (Requisites ?? []).Select(requisite => new RequisiteItemDto(requisite.Name, requisite.Description)).ToList());
}