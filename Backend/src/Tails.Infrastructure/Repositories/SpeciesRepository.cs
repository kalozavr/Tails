using Microsoft.EntityFrameworkCore;
using Tails.Application.Species;

namespace Tails.Infrastructure.Repositories;

public class SpeciesRepository(ApplicationDbContext dbContext) : ISpeciesRepository
{
    public async Task<bool> IsSpeciesAndBreedExistAsync(
        Guid speciesId,
        Guid breedId,
        CancellationToken cancellationToken = default) =>
        await dbContext.species
            .AsNoTracking()
            .AnyAsync(
                s => s.Id == speciesId && s.Breeds.Any(b => b.Id == breedId),
                cancellationToken);
}