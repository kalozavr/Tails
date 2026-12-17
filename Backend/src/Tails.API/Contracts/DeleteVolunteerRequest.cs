using Tails.Application.Volunteers;

namespace Tails.API.Contracts;

public record DeleteVolunteerRequest(Guid VolunteerId)
{
    public DeleteVolunteerCommand ToCommand() => new(VolunteerId);
}