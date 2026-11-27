namespace Tails.API.Contracts;

public record RequisiteRequest(string Name, string Description);

public record UpdateVolunteerRequisitesRequest(
    IReadOnlyList<RequisiteRequest> Requisites);