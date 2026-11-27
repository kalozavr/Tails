using FluentValidation;
using Tails.API.Contracts;

namespace Tails.API.Validation;

public class UpdateVolunteerRequisitesRequestValidator : AbstractValidator<UpdateVolunteerRequisitesRequest>
{
    public UpdateVolunteerRequisitesRequestValidator()
    {
        RuleForEach(x => x.Requisites).ChildRules(requisite =>
        {
            requisite.RuleFor(x => x.Name)
                .NotEmpty()
                .WithError("requisite.name.empty", "Requisite name cannot be empty");

            requisite.RuleFor(x => x.Description)
                .NotEmpty()
                .WithError("requisite.description.empty", "Requisite description cannot be empty");
        });
    }
}