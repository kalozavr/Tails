using Tails.Domain.Pets;

namespace Tails.Application.Pets;

public record CreatePetCommand(
    Guid VolunteerId,
    Guid PetId,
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
    IReadOnlyList<RequisiteItemDto> Requisites);

public record RequisiteItemDto(string Name, string Description);
