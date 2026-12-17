namespace Tails.Application.Pets;

public record DeletePetPhotosCommand(
    Guid VolunteerId,
    Guid PetId,
    IReadOnlyList<string> StorageKeys);
