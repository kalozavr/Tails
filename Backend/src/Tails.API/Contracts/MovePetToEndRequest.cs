using Tails.Application.Pets;

namespace Tails.API.Contracts;

public record MovePetToEndRequest(Guid VolunteerId, Guid PetId)
{
    public MovePetToEndCommand ToCommand() => new(VolunteerId, PetId);
}