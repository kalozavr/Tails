namespace Tails.Application.Volunteers;

public record UpdateVolunteerMainInfoCommand(
    Guid VolunteerId,
    string FullName,
    string Email,
    string Description,
    string PhoneNumber,
    int ExperienceYears);
