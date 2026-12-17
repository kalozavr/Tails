using Tails.Application.Pets;

namespace Tails.API.Contracts;

public record MovePetToStartRequest(Guid VolunteerId, Guid PetId)
{
    public MovePetToStartCommand ToCommand() => new(VolunteerId, PetId);
}