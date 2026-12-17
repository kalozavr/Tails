namespace Tails.Application.Volunteers;

public record UpdateVolunteerRequisitesCommand(
    Guid VolunteerId,
    IReadOnlyList<RequisiteItem> Requisites);
