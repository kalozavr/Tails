using Tails.Application.Volunteers;

namespace Tails.API.Contracts;

public record UpdateVolunteerMainInfoRequest(
    string FullName,
    string Email,
    string Description,
    string PhoneNumber,
    int ExperienceYears)
{
    public UpdateVolunteerMainInfoCommand ToCommand(Guid volunteerId) =>
        new(volunteerId, FullName, Email, Description, PhoneNumber, ExperienceYears);
}