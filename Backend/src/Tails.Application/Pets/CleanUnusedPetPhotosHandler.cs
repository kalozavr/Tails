using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tails.Application.Files;
using Tails.Application.Options;

namespace Tails.Application.Pets;

public class CleanUnusedPetPhotosHandler(
    IFilesProvider filesProvider,
    IPetPhotosRepository petPhotosRepository,
    IOptions<PetPhotosOptions> petPhotosOptions,
    ILogger<CleanUnusedPetPhotosHandler> logger)
{
    private readonly PetPhotosOptions _options = petPhotosOptions.Value;

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var storedFiles = await filesProvider.ListFiles(_options.BucketName, cancellationToken);
        var usedKeys = await petPhotosRepository.GetAllStorageKeysAsync(cancellationToken);
        var usedKeySet = usedKeys.ToHashSet(StringComparer.Ordinal);

        var deleteBeforeUtc = DateTime.UtcNow.AddHours(-_options.UnusedFileRetentionHours);
        var unusedFiles = storedFiles
            .Where(file => !usedKeySet.Contains(file.Name))
            .Where(file => file.LastModifiedUtc is null || file.LastModifiedUtc.Value.ToUniversalTime() <= deleteBeforeUtc)
            .ToList();

        foreach (var file in unusedFiles)
        {
            await filesProvider.DeleteFile(_options.BucketName, file.Name, cancellationToken);
            logger.LogInformation(
                "Unused file {FileName} was deleted from MinIO bucket {BucketName}",
                file.Name,
                _options.BucketName);
        }

        logger.LogInformation(
            "Unused pet photos cleanup finished. Removed {RemovedCount} files from bucket {BucketName}",
            unusedFiles.Count,
            _options.BucketName);
    }
}
