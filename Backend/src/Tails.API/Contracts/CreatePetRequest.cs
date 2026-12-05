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
    IReadOnlyList<RequisiteRequestDto> Requisites);