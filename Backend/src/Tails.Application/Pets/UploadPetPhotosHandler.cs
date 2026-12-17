using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tails.Application.Files;
using Tails.Application.Options;
using Tails.Application.Volunteers;
using Tails.Domain.Pets;
using Tails.Domain.Shared;

namespace Tails.Application.Pets;

public class UploadPetPhotosHandler(
    IVolunteersRepository volunteersRepository,
    IFilesProvider filesProvider,
    IOptions<PetPhotosOptions> petPhotosOptions,
    ILogger<UploadPetPhotosHandler> logger)
{
    private readonly PetPhotosOptions _options = petPhotosOptions.Value;

    public async Task<Result<IReadOnlyList<string>, Error>> HandleAsync(
        UploadPetPhotosCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Files is null || command.Files.Count == 0)
            return Error.Validation("pet.photos.empty", "At least one photo is required");

        var volunteer = await volunteersRepository.GetByIdWithPetsAsync(
            command.VolunteerId,
            cancellationToken: cancellationToken);
        if (volunteer is null)
            return Error.NotFound("volunteer.notfound", "Volunteer not found");

        var pet = volunteer.Pets.FirstOrDefault(p => p.Id == command.PetId && !p.IsDeleted);
        if (pet is null)
            return Error.NotFound("pet.notfound", "Pet not found");

        using var semaphore = new SemaphoreSlim(_options.MaxConcurrentUploads);

        var uploadedKeys = new List<string>(command.Files.Count);
        var uploadTasks = command.Files.Select(async file =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                var storageKey = BuildStorageKey(command.PetId, file.FileName);
                await filesProvider.UploadFile(file.Content, _options.BucketName, storageKey, cancellationToken);
                return storageKey;
            }
            finally
            {
                semaphore.Release();
            }
        });

        var keys = await Task.WhenAll(uploadTasks);

        foreach (var storageKey in keys)
        {
            var photo = PetPhoto.Create(storageKey);
            if (photo.IsFailure)
                return photo.Error;

            var addPhotoResult = pet.AddPhoto(photo.Value);
            if (addPhotoResult.IsFailure)
                return addPhotoResult.Error;

            uploadedKeys.Add(storageKey);
        }

        await volunteersRepository.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Uploaded {PhotosCount} photos for pet {PetId} of volunteer {VolunteerId}",
            uploadedKeys.Count,
            command.PetId,
            command.VolunteerId);

        return uploadedKeys;
    }

    private static string BuildStorageKey(Guid petId, string fileName) =>
        $"{petId}/{Guid.NewGuid()}_{fileName}";
}