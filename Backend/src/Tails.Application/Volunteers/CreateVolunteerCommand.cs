namespace Tails.Application.Volunteers;

public record CreateVolunteerCommand(
    string FullName,
    string Email,
    string PhoneNumber,
    int ExperienceYears);
