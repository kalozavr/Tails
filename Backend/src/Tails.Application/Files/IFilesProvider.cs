namespace Tails.Application.Files;

public interface IFilesProvider
{
    Task UploadFile(
        Stream stream,
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default);

    Task DeleteFile(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default);

    Task<string> GetPresignedUrl(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default);
}