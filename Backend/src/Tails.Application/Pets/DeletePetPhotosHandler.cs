using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tails.Application.Files;
using Tails.Application.Options;
using Tails.Application.Volunteers;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class DeletePetPhotosHandler(
    IVolunteersRepository volunteersRepository,
    IFilesProvider filesProvider,
    IOptions<PetPhotosOptions> petPhotosOptions,
    ILogger<DeletePetPhotosHandler> logger)
{
    private readonly PetPhotosOptions _options = petPhotosOptions.Value;

    public async Task<UnitResult<Error>> HandleAsync(
        DeletePetPhotosCommand command,
        CancellationToken cancellationToken = default)
    {
        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var pet = volunteer.Pets.FirstOrDefault(p => p.Id == command.PetId && !p.IsDeleted);
        if (pet is null)
            return Error.NotFound("pet.notfound", "Pet not found");

        var removeResult = pet.RemovePhotos(command.StorageKeys);
        if (removeResult.IsFailure)
            return removeResult.Error;

        foreach (var storageKey in command.StorageKeys)
        {
            await filesProvider.DeleteFile(_options.BucketName, storageKey, cancellationToken);
        }

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Deleted {PhotosCount} photos for pet {PetId} of volunteer {VolunteerId}",
            command.StorageKeys.Count,
            command.PetId,
            command.VolunteerId);

        return UnitResult.Success<Error>();
    }
}