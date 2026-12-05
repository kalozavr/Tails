namespace Tails.API.Contracts;

public record DeletePetPhotosRequest(IReadOnlyList<string> StorageKeys);