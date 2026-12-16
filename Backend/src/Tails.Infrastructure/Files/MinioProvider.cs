using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Tails.Application.Files;
using Tails.Application.Options;

namespace Tails.Infrastructure.Files;

public class MinioProvider(
    IMinioClient minioClient,
    IOptions<MinioOptions> minioOptions,
    ILogger<MinioProvider> logger) : IFilesProvider
{
    private readonly MinioOptions _options = minioOptions.Value;

    public async Task UploadFile(
        Stream stream,
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        await EnsureBucketExistsAsync(bucketName, cancellationToken);

        var objectSize = stream.CanSeek ? stream.Length : -1;

        var putObjectArgs = new PutObjectArgs()
            .WithBucket(bucketName)
            .WithObject(fileName)
            .WithStreamData(stream)
            .WithObjectSize(objectSize);

        await minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

        logger.LogInformation(
            "File {FileName} was uploaded to MinIO bucket {BucketName}",
            fileName,
            bucketName);
    }

    public async Task DeleteFile(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        var removeObjectArgs = new RemoveObjectArgs()
            .WithBucket(bucketName)
            .WithObject(fileName);

        await minioClient.RemoveObjectAsync(removeObjectArgs, cancellationToken);

        logger.LogInformation(
            "File {FileName} was deleted from MinIO bucket {BucketName}",
            fileName,
            bucketName);
    }

    public async Task<string> GetPresignedUrl(
        string bucketName,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        var presignedGetObjectArgs = new PresignedGetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(fileName)
            .WithExpiry(_options.PresignedUrlExpirySeconds);

        var url = await minioClient.PresignedGetObjectAsync(presignedGetObjectArgs);

        logger.LogInformation(
            "Presigned URL was generated for file {FileName} in MinIO bucket {BucketName}",
            fileName,
            bucketName);

        return url;
    }

    public async Task<IReadOnlyList<StoredFile>> ListFiles(
        string bucketName,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bucketName);

        var bucketExists = await minioClient.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(bucketName),
            cancellationToken);

        if (!bucketExists)
            return [];

        var files = new List<StoredFile>();
        var listArgs = new ListObjectsArgs()
            .WithBucket(bucketName)
            .WithRecursive(true);

        await foreach (var item in minioClient.ListObjectsEnumAsync(listArgs, cancellationToken))
        {
            if (item.IsDir || string.IsNullOrWhiteSpace(item.Key))
                continue;

            files.Add(new StoredFile(item.Key, item.LastModifiedDateTime));
        }

        return files;
    }

    private async Task EnsureBucketExistsAsync(string bucketName, CancellationToken cancellationToken)
    {
        var bucketExistsArgs = new BucketExistsArgs().WithBucket(bucketName);
        var exists = await minioClient.BucketExistsAsync(bucketExistsArgs, cancellationToken);
        if (exists)
            return;

        var makeBucketArgs = new MakeBucketArgs().WithBucket(bucketName);
        await minioClient.MakeBucketAsync(makeBucketArgs, cancellationToken);

        logger.LogInformation("MinIO bucket {BucketName} was created", bucketName);
    }
}