using FluentValidation;
using Tails.API.Contracts;
using Tails.Domain.Shared;

namespace Tails.API.Validation;

public class UpdateVolunteerMainInfoRequestValidator : AbstractValidator<UpdateVolunteerMainInfoRequest>
{
    public UpdateVolunteerMainInfoRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithError("volunteer.fullname.empty", "Full name cannot be empty", nameof(UpdateVolunteerMainInfoRequest.FullName));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithError("volunteer.email.invalid", "Email is invalid", nameof(UpdateVolunteerMainInfoRequest.Email));

        RuleFor(x => x.PhoneNumber)
            .Must(BeValidPhoneNumber)
            .WithError("phone.invalid", "Phone number format is invalid", nameof(UpdateVolunteerMainInfoRequest.PhoneNumber));

        RuleFor(x => x.ExperienceYears)
            .GreaterThanOrEqualTo(0)
            .WithError("volunteer.experience.negative", "Experience cannot be negative", nameof(UpdateVolunteerMainInfoRequest.ExperienceYears));
    }

    private static bool BeValidPhoneNumber(string phoneNumber) =>
        PhoneNumber.Create(phoneNumber).IsSuccess;
}