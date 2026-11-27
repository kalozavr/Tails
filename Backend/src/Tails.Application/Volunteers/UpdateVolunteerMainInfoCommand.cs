namespace Tails.Application.Volunteers;

public record UpdateVolunteerMainInfoCommand(
    string FullName,
    string Email,
    string Description,
    string PhoneNumber,
    int ExperienceYears);