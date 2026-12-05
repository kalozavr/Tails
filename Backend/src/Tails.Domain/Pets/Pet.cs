using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Text;
using Tails.Domain.Shared;

namespace Tails.Domain.Pets
{
    public class Pet : SoftDeletableEntity
    {
        // EF Core
        private Pet() { }

        public const int MaxNameLength = 100;
        public const int MaxDescriptionLength = 2000;
        private readonly List<Requisite> _requisites = [];
        private readonly List<PetPhoto> _photos = [];

        // Required
        public string Name { get; private set; }
        public SpeciesBreed SpeciesBreed { get; private set; }
        public PhoneNumber OwnerPhoneNumber { get; private set; }

        // Default values
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public PetStatus Status { get; private set; } = PetStatus.NeedsHelp;

        // Optional
        public string Description { get; private set; } = string.Empty;
        public string Color { get; private set; } = string.Empty;
        public string HealthInfo { get; private set; } = string.Empty;
        public Address Address { get; private set; }
        public double Weight { get; private set; } = default;
        public double Height { get; private set; } = default;
        public bool IsNeutered { get; private set; } = default;
        public DateTime DateOfBirth { get; private set; } = default;
        public bool IsVaccinated { get; private set; } = default;
        public int Position { get; private set; }
        public IReadOnlyList<Requisite> Requisites => _requisites;
        public IReadOnlyList<PetPhoto> Photos => _photos;

        private Pet(Guid id, string name, SpeciesBreed speciesBreed, PhoneNumber ownerPhoneNumber, Address address)
        : base(id)
        {
            Name = name;
            SpeciesBreed = speciesBreed;
            OwnerPhoneNumber = ownerPhoneNumber;
            Address = address;
        }

        public static Result<Pet, Error> Create(Guid id, string name, SpeciesBreed speciesBreed, PhoneNumber ownerPhoneNumber, Address address)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > MaxNameLength)
            {
                return Error.Validation("pet.name.invalid", $"Pet name is required (max {MaxNameLength} characters)");
            }

            if (speciesBreed is null)
            {
                return Error.Validation("pet.speciesbreed.null", "Species and breed must be specified");
            }

            if (ownerPhoneNumber is null)
            {
                return Error.Validation("pet.phone.null", "Owner phone number must be specified");
            }

            if (address is null)
            {
                return Error.Validation("pet.address.null", "Address must be specified");
            }

            return new Pet(id, name.Trim(), speciesBreed, ownerPhoneNumber, address);
        }

        public UnitResult<Error> SetPhysicalInfo(string color, double weight, double height)
        {
            if (weight <= 0)
            {
                return Error.Validation("pet.weight.invalid", "Weight must be greater than zero");
            }

            if (height <= 0)
            {
                return Error.Validation("pet.height.invalid", "Height must be greater than zero");
            }

            Color = color;
            Weight = weight;
            Height = height;
            return UnitResult.Success<Error>();
        }

        public UnitResult<Error> SetDateOfBirth(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.UtcNow)
            {
                return Error.Validation("pet.birthdate.future", "Date of birth cannot be in the future");
            }

            DateOfBirth = dateOfBirth;
            return UnitResult.Success<Error>();
        }

        public void UpdateHealth(string healthInfo, bool isNeutered, bool isVaccinated)
        {
            HealthInfo = healthInfo;
            IsNeutered = isNeutered;
            IsVaccinated = isVaccinated;
        }

        public void UpdateDescription(string description) => Description = description;

        public void SetColor(string color) => Color = color ?? string.Empty;

        public void ChangeStatus(PetStatus status) => Status = status;

        public UnitResult<Error> AddRequisite(Requisite requisite)
        {
            if (requisite is null)
            {
                return Error.Validation("pet.requisite.null", "Requisite cannot be null");
            }

            if (_requisites.Contains(requisite))
            {
                return Error.Validation("pet.requisite.duplicate", "This requisite was already added");
            }

            _requisites.Add(requisite);
            return UnitResult.Success<Error>();
        }

        public UnitResult<Error> AddPhoto(PetPhoto photo)
        {
            if (photo is null)
                return Error.Validation("pet.photo.null", "Photo cannot be null");

            if (_photos.Any(p => p.StorageKey == photo.StorageKey))
                return Error.Validation("pet.photo.duplicate", "This photo was already added");

            _photos.Add(photo);
            return UnitResult.Success<Error>();
        }

        public UnitResult<Error> RemovePhoto(string storageKey)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return Error.Validation("pet.photo.key.empty", "Photo storage key is required");

            var photo = _photos.FirstOrDefault(p => p.StorageKey == storageKey);
            if (photo is null)
                return Error.NotFound("pet.photo.notfound", "Photo not found");

            _photos.Remove(photo);
            return UnitResult.Success<Error>();
        }

        public UnitResult<Error> RemovePhotos(IEnumerable<string> storageKeys)
        {
            var keys = storageKeys?.Distinct().ToList() ?? [];
            if (keys.Count == 0)
                return Error.Validation("pet.photo.keys.empty", "At least one photo key is required");

            foreach (var key in keys)
            {
                var removeResult = RemovePhoto(key);
                if (removeResult.IsFailure)
                    return removeResult.Error;
            }

            return UnitResult.Success<Error>();
        }

        public UnitResult<Error> HardDelete()
        {
            if (!IsDeleted)
                return Error.Validation("pet.harddelete.not.softdeleted", "Pet must be soft deleted before hard delete");

            return UnitResult.Success<Error>();
        }

        internal void SetPosition(int position) => Position = position;
    }
}
