using Tails.Application.Pets;

namespace Tails.API.Contracts;

public record UploadPetPhotosRequest(Guid VolunteerId, Guid PetId, IReadOnlyList<IFormFile> Files)
{
    public UploadPetPhotosCommand ToCommand() =>
        new(
            VolunteerId,
            PetId,
            Files.Select(file => new PetPhotoUploadItem(file.OpenReadStream(), file.FileName)).ToList());
}