namespace Tails.Application.Files;

public record StoredFile(string Name, DateTime? LastModifiedUtc);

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

    Task<IReadOnlyList<StoredFile>> ListFiles(
        string bucketName,
        CancellationToken cancellationToken = default);
}