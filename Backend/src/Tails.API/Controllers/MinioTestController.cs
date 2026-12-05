using Microsoft.AspNetCore.Mvc;
using Tails.API.Response;
using Tails.Application.Files;
using Tails.Domain.Shared;

namespace Tails.API.Controllers;

[ApiController]
[Route("testing/minio")]
public class MinioTestController(IFilesProvider filesProvider) : ControllerBase
{
    [HttpPost("upload")]
    [RequestSizeLimit(52_428_800)]
    public async Task<ActionResult> Upload(
        IFormFile file,
        [FromQuery] string bucket,
        [FromQuery] string? fileName,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return Error.Validation("file.empty", "File is required").ToResponse();

        if (string.IsNullOrWhiteSpace(bucket))
            return Error.Validation("bucket.empty", "Bucket name is required").ToResponse();

        var objectName = string.IsNullOrWhiteSpace(fileName) ? file.FileName : fileName;

        await using var stream = file.OpenReadStream();
        await filesProvider.UploadFile(stream, bucket, objectName, cancellationToken);

        return new OkObjectResult(Envelope.Ok(new
        {
            Bucket = bucket,
            FileName = objectName,
            Size = file.Length
        }));
    }

    [HttpDelete]
    public async Task<ActionResult> Delete(
        [FromQuery] string bucket,
        [FromQuery] string fileName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(bucket))
            return Error.Validation("bucket.empty", "Bucket name is required").ToResponse();

        if (string.IsNullOrWhiteSpace(fileName))
            return Error.Validation("file.empty", "File name is required").ToResponse();

        await filesProvider.DeleteFile(bucket, fileName, cancellationToken);
        return new OkObjectResult(Envelope.Ok());
    }

    [HttpGet("presigned-url")]
    public async Task<ActionResult> GetPresignedUrl(
        [FromQuery] string bucket,
        [FromQuery] string fileName,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(bucket))
            return Error.Validation("bucket.empty", "Bucket name is required").ToResponse();

        if (string.IsNullOrWhiteSpace(fileName))
            return Error.Validation("file.empty", "File name is required").ToResponse();

        var url = await filesProvider.GetPresignedUrl(bucket, fileName, cancellationToken);
        return new OkObjectResult(Envelope.Ok(new { Url = url }));
    }
}