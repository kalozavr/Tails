namespace Tails.Application.Species;

public interface ISpeciesRepository
{
    Task<bool> IsSpeciesAndBreedExistAsync(
        Guid speciesId,
        Guid breedId,
        CancellationToken cancellationToken = default);
}