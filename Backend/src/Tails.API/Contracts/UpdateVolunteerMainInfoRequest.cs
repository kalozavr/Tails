namespace Tails.API.Contracts;

public record UpdateVolunteerMainInfoRequest(
    string FullName,
    string Email,
    string Description,
    string PhoneNumber,
    int ExperienceYears);