using Microsoft.EntityFrameworkCore;
using Tails.Application.Pets;

namespace Tails.Infrastructure.Repositories;

public class PetPhotosRepository(ApplicationDbContext dbContext) : IPetPhotosRepository
{
    public async Task<IReadOnlyList<string>> GetAllStorageKeysAsync(CancellationToken cancellationToken = default)
    {
        var pets = await dbContext.pets
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return pets
            .SelectMany(pet => pet.Photos)
            .Select(photo => photo.StorageKey)
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Distinct()
            .ToList();
    }
}
