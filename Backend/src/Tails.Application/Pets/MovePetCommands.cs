namespace Tails.Application.Pets;

public record MovePetPositionCommand(Guid VolunteerId, Guid PetId, int Position);

public record MovePetToStartCommand(Guid VolunteerId, Guid PetId);

public record MovePetToEndCommand(Guid VolunteerId, Guid PetId);
