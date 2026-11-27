using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Tails.API.Contracts;
using Tails.API.Response;
using Tails.API.Validation;
using Tails.Application.Volunteers;

namespace Tails.API.Controllers;

[ApiController]
[Route("volunteers")]
public class VolunteersController : ControllerBase
{
    private readonly UpdateVolunteerMainInfoHandler _updateMainInfoHandler;
    private readonly UpdateVolunteerSocialNetworksHandler _updateSocialNetworksHandler;
    private readonly UpdateVolunteerRequisitesHandler _updateRequisitesHandler;
    private readonly DeleteVolunteerHandler _deleteVolunteerHandler;
    private readonly IValidator<UpdateVolunteerMainInfoRequest> _mainInfoValidator;
    private readonly IValidator<UpdateVolunteerSocialNetworksRequest> _socialNetworksValidator;
    private readonly IValidator<UpdateVolunteerRequisitesRequest> _requisitesValidator;

    public VolunteersController(
        UpdateVolunteerMainInfoHandler updateMainInfoHandler,
        UpdateVolunteerSocialNetworksHandler updateSocialNetworksHandler,
        UpdateVolunteerRequisitesHandler updateRequisitesHandler,
        DeleteVolunteerHandler deleteVolunteerHandler,
        IValidator<UpdateVolunteerMainInfoRequest> mainInfoValidator,
        IValidator<UpdateVolunteerSocialNetworksRequest> socialNetworksValidator,
        IValidator<UpdateVolunteerRequisitesRequest> requisitesValidator)
    {
        _updateMainInfoHandler = updateMainInfoHandler;
        _updateSocialNetworksHandler = updateSocialNetworksHandler;
        _updateRequisitesHandler = updateRequisitesHandler;
        _deleteVolunteerHandler = deleteVolunteerHandler;
        _mainInfoValidator = mainInfoValidator;
        _socialNetworksValidator = socialNetworksValidator;
        _requisitesValidator = requisitesValidator;
    }

    [HttpPut("{id:guid}/main-info")]
    public async Task<ActionResult> UpdateMainInfo(
        Guid id,
        [FromBody] UpdateVolunteerMainInfoRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _mainInfoValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToErrors().ToResponse();

        var command = new UpdateVolunteerMainInfoCommand(
            request.FullName,
            request.Email,
            request.Description,
            request.PhoneNumber,
            request.ExperienceYears);

        var result = await _updateMainInfoHandler.HandleAsync(id, command, cancellationToken);
        return result.ToResponse();
    }

    [HttpPut("{id:guid}/social-networks")]
    public async Task<ActionResult> UpdateSocialNetworks(
        Guid id,
        [FromBody] UpdateVolunteerSocialNetworksRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _socialNetworksValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToErrors().ToResponse();

        var items = (request.SocialNetworks ?? [])
            .Select(n => new SocialNetworkItem(n.Name, n.Link))
            .ToList();

        var result = await _updateSocialNetworksHandler.HandleAsync(id, items, cancellationToken);
        return result.ToResponse();
    }

    [HttpPut("{id:guid}/requisites")]
    public async Task<ActionResult> UpdateRequisites(
        Guid id,
        [FromBody] UpdateVolunteerRequisitesRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _requisitesValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToErrors().ToResponse();

        var items = (request.Requisites ?? [])
            .Select(r => new RequisiteItem(r.Name, r.Description))
            .ToList();

        var result = await _updateRequisitesHandler.HandleAsync(id, items, cancellationToken);
        return result.ToResponse();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _deleteVolunteerHandler.HandleAsync(id, cancellationToken);
        return result.ToResponse();
    }
}