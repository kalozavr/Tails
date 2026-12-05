namespace Tails.Application.Options;

public class PetPhotosOptions
{
    public const string SectionName = "PetPhotos";

    public string BucketName { get; set; } = "pet-photos";
    public int MaxConcurrentUploads { get; set; } = 3;
}