using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Tails.Application.Species;
using Tails.Application.Volunteers;
using Tails.Domain.Pets;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class CreatePetHandler(
    IVolunteersRepository volunteersRepository,
    ISpeciesRepository speciesRepository,
    ILogger<CreatePetHandler> logger)
{
    public async Task<Result<Guid, Error>> HandleAsync(
        CreatePetCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var speciesExists = await speciesRepository.IsSpeciesAndBreedExistAsync(
            command.SpeciesId,
            command.BreedId,
            cancellationToken);

        if (!speciesExists)
            return Error.NotFound("species.breed.notfound", "Species or breed was not found");

        var speciesBreed = SpeciesBreed.Create(command.SpeciesId, command.BreedId);
        if (speciesBreed.IsFailure)
            return speciesBreed.Error;

        var phoneNumber = PhoneNumber.Create(command.OwnerPhoneNumber);
        if (phoneNumber.IsFailure)
            return phoneNumber.Error;

        var address = Address.Create(command.AddressCity, command.AddressStreet, command.AddressHouse);
        if (address.IsFailure)
            return address.Error;

        var petResult = Pet.Create(
            command.PetId,
            command.Name,
            speciesBreed.Value,
            phoneNumber.Value,
            address.Value);

        if (petResult.IsFailure)
            return petResult.Error;

        var pet = petResult.Value;

        if (!string.IsNullOrWhiteSpace(command.Description))
            pet.UpdateDescription(command.Description);

        pet.UpdateHealth(command.HealthInfo, command.IsNeutered, command.IsVaccinated);
        pet.ChangeStatus(command.Status);

        if (command.DateOfBirth.HasValue)
        {
            var birthResult = pet.SetDateOfBirth(command.DateOfBirth.Value);
            if (birthResult.IsFailure)
                return birthResult.Error;
        }

        if (command.Weight.HasValue && command.Height.HasValue)
        {
            var physicalResult = pet.SetPhysicalInfo(command.Color, command.Weight.Value, command.Height.Value);
            if (physicalResult.IsFailure)
                return physicalResult.Error;
        }
        else if (!string.IsNullOrWhiteSpace(command.Color))
        {
            pet.SetColor(command.Color);
        }

        foreach (var requisiteDto in command.Requisites)
        {
            var requisite = Requisite.Create(requisiteDto.Name, requisiteDto.Description);
            if (requisite.IsFailure)
                return requisite.Error;

            var addRequisiteResult = pet.AddRequisite(requisite.Value);
            if (addRequisiteResult.IsFailure)
                return addRequisiteResult.Error;
        }

        var addPetResult = volunteer.AddPet(pet);
        if (addPetResult.IsFailure)
            return addPetResult.Error;

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Pet {PetId} was created for volunteer {VolunteerId}",
            pet.Id,
            command.VolunteerId);

        return pet.Id;
    }
}