using Tails.Application.Volunteers;

namespace Tails.API.Contracts;

public record CreateVolunteerRequest(
    string FullName,
    string Email,
    string PhoneNumber,
    int ExperienceYears)
{
    public CreateVolunteerCommand ToCommand() =>
        new(FullName, Email, PhoneNumber, ExperienceYears);
}