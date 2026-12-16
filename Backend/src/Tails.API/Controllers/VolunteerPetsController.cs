using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Tails.API.Contracts;
using Tails.API.Response;
using Tails.API.Validation;
using Tails.Application.Pets;
using Tails.Domain.Shared;

namespace Tails.API.Controllers;

[ApiController]
[Route("volunteers/{volunteerId:guid}/pets")]
public class VolunteerPetsController : ControllerBase
{
    private readonly CreatePetHandler _createPetHandler;
    private readonly UploadPetPhotosHandler _uploadPetPhotosHandler;
    private readonly DeletePetPhotosHandler _deletePetPhotosHandler;
    private readonly MovePetPositionHandler _movePetPositionHandler;
    private readonly MovePetToStartHandler _movePetToStartHandler;
    private readonly MovePetToEndHandler _movePetToEndHandler;
    private readonly IValidator<CreatePetRequest> _createPetValidator;
    private readonly IValidator<MovePetPositionRequest> _movePetPositionValidator;

    public VolunteerPetsController(
        CreatePetHandler createPetHandler,
        UploadPetPhotosHandler uploadPetPhotosHandler,
        DeletePetPhotosHandler deletePetPhotosHandler,
        MovePetPositionHandler movePetPositionHandler,
        MovePetToStartHandler movePetToStartHandler,
        MovePetToEndHandler movePetToEndHandler,
        IValidator<CreatePetRequest> createPetValidator,
        IValidator<MovePetPositionRequest> movePetPositionValidator)
    {
        _createPetHandler = createPetHandler;
        _uploadPetPhotosHandler = uploadPetPhotosHandler;
        _deletePetPhotosHandler = deletePetPhotosHandler;
        _movePetPositionHandler = movePetPositionHandler;
        _movePetToStartHandler = movePetToStartHandler;
        _movePetToEndHandler = movePetToEndHandler;
        _createPetValidator = createPetValidator;
        _movePetPositionValidator = movePetPositionValidator;
    }

    [HttpPost]
    public async Task<ActionResult> Create(
        Guid volunteerId,
        [FromBody] CreatePetRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _createPetValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToErrors().ToResponse();

        var command = new CreatePetCommand(
            Guid.NewGuid(),
            request.Name,
            request.SpeciesId,
            request.BreedId,
            request.OwnerPhoneNumber,
            request.AddressCity,
            request.AddressStreet,
            request.AddressHouse,
            request.Description,
            request.Color,
            request.HealthInfo,
            request.Weight,
            request.Height,
            request.DateOfBirth,
            request.IsNeutered,
            request.IsVaccinated,
            request.Status,
            (request.Requisites ?? []).Select(r => new RequisiteItemDto(r.Name, r.Description)).ToList());

        var result = await _createPetHandler.HandleAsync(volunteerId, command, cancellationToken);
        return result.ToResponse();
    }

    [HttpPost("{petId:guid}/photos")]
    [RequestSizeLimit(104_857_600)]
    public async Task<ActionResult> UploadPhotos(
        Guid volunteerId,
        Guid petId,
        [FromForm] List<IFormFile> files,
        CancellationToken cancellationToken)
    {
        if (files is null || files.Count == 0)
            return Error.Validation("pet.photos.empty", "At least one photo is required").ToResponse();

        var uploadItems = new List<PetPhotoUploadItem>(files.Count);
        var streams = new List<Stream>(files.Count);

        foreach (var file in files)
        {
            var stream = file.OpenReadStream();
            streams.Add(stream);
            uploadItems.Add(new PetPhotoUploadItem(stream, file.FileName));
        }

        try
        {
            var result = await _uploadPetPhotosHandler.HandleAsync(
                volunteerId,
                petId,
                uploadItems,
                cancellationToken);

            return result.ToResponse();
        }
        finally
        {
            foreach (var stream in streams)
                await stream.DisposeAsync();
        }
    }

    [HttpDelete("{petId:guid}/photos")]
    public async Task<ActionResult> DeletePhotos(
        Guid volunteerId,
        Guid petId,
        [FromBody] DeletePetPhotosRequest request,
        CancellationToken cancellationToken)
    {
        if (request.StorageKeys is null || request.StorageKeys.Count == 0)
            return Error.Validation("pet.photo.keys.empty", "At least one photo key is required").ToResponse();

        var result = await _deletePetPhotosHandler.HandleAsync(
            volunteerId,
            petId,
            request.StorageKeys,
            cancellationToken);

        return result.ToResponse();
    }

    [HttpPut("{petId:guid}/position")]
    public async Task<ActionResult> MovePosition(
        Guid volunteerId,
        Guid petId,
        [FromBody] MovePetPositionRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _movePetPositionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return validation.ToErrors().ToResponse();

        var result = await _movePetPositionHandler.HandleAsync(
            volunteerId,
            petId,
            request.Position,
            cancellationToken);

        return result.ToResponse();
    }

    [HttpPut("{petId:guid}/position/start")]
    public async Task<ActionResult> MoveToStart(
        Guid volunteerId,
        Guid petId,
        CancellationToken cancellationToken)
    {
        var result = await _movePetToStartHandler.HandleAsync(volunteerId, petId, cancellationToken);
        return result.ToResponse();
    }

    [HttpPut("{petId:guid}/position/end")]
    public async Task<ActionResult> MoveToEnd(
        Guid volunteerId,
        Guid petId,
        CancellationToken cancellationToken)
    {
        var result = await _movePetToEndHandler.HandleAsync(volunteerId, petId, cancellationToken);
        return result.ToResponse();
    }
}