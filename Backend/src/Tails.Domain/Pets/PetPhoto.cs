using CSharpFunctionalExtensions;
using Tails.Domain.Shared;

namespace Tails.Domain.Pets;

public class PetPhoto : ValueObject
{
    public const int MaxStorageKeyLength = 500;

    public string StorageKey { get; }

    private PetPhoto() { }

    private PetPhoto(string storageKey) => StorageKey = storageKey;

    public static Result<PetPhoto, Error> Create(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey) || storageKey.Trim().Length > MaxStorageKeyLength)
            return Error.Validation("pet.photo.key.invalid", "Photo storage key is invalid");

        return new PetPhoto(storageKey.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StorageKey;
    }
}