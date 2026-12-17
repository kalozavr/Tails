using Tails.Application.Volunteers;

namespace Tails.API.Contracts;

public record RequisiteRequest(string Name, string Description);

public record UpdateVolunteerRequisitesRequest(
    IReadOnlyList<RequisiteRequest> Requisites)
{
    public UpdateVolunteerRequisitesCommand ToCommand(Guid volunteerId) =>
        new(
            volunteerId,
            (Requisites ?? []).Select(requisite => new RequisiteItem(requisite.Name, requisite.Description)).ToList());
}