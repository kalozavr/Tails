using Tails.Application.Pets;

namespace Tails.API.Contracts;

public record MovePetPositionRequest(int Position)
{
    public MovePetPositionCommand ToCommand(Guid volunteerId, Guid petId) =>
        new(volunteerId, petId, Position);
}
