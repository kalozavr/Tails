using Tails.Application.Pets;

namespace Tails.API.Contracts;

public record DeletePetPhotosRequest(IReadOnlyList<string> StorageKeys)
{
    public DeletePetPhotosCommand ToCommand(Guid volunteerId, Guid petId) =>
        new(volunteerId, petId, StorageKeys ?? []);
}