namespace Tails.Application.Pets;

public record UploadPetPhotosCommand(
    Guid VolunteerId,
    Guid PetId,
    IReadOnlyList<PetPhotoUploadItem> Files);
