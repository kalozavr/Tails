using CSharpFunctionalExtensions;
using Tails.Domain.Pets;
using Tails.Domain.Shared;

namespace Tails.Domain.Volunteers;

public class Volunteer : SoftDeletableEntity
{
    private readonly List<SocialNetwork> _socialNetworks = [];
    private readonly List<Requisite> _requisites = [];
    private readonly List<Pet> _pets = [];

    public string FullName { get; private set; }
    public string Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public int ExperienceYears { get; private set; }

    public IReadOnlyList<SocialNetwork> SocialNetworks => _socialNetworks;
    public IReadOnlyList<Requisite> Requisites => _requisites;
    public IReadOnlyList<Pet> Pets => _pets;

    // EF Core
    private Volunteer() { }

    private Volunteer(Guid id, string fullName, string email, PhoneNumber phoneNumber, int experienceYears)
        : base(id)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        ExperienceYears = experienceYears;
    }

    public static Result<Volunteer, Error> Create(
        Guid id, string fullName, string email, PhoneNumber phoneNumber, int experienceYears)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return Error.Validation("volunteer.fullname.empty", "Full name cannot be empty");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return Error.Validation("volunteer.email.invalid", "Email is invalid");

        if (phoneNumber is null || string.IsNullOrWhiteSpace(phoneNumber.Value))
            return Error.Validation("volunteer.phone.empty", "Phone number cannot be empty");

        if (experienceYears < 0)
            return Error.Validation("volunteer.experience.negative", "Experience cannot be negative");

        return new Volunteer(id, fullName.Trim(), email.Trim(), phoneNumber, experienceYears);
    }

    // The three counting methods: take a list of pets, count by status
    public int CountPetsFoundHome(IEnumerable<Pet> pets) =>
        pets.Count(p => p.Status == PetStatus.FoundHome);

    public int CountPetsLookingForHome(IEnumerable<Pet> pets) =>
        pets.Count(p => p.Status == PetStatus.LookingForHome);

    public int CountPetsInTreatment(IEnumerable<Pet> pets) =>
        pets.Count(p => p.Status == PetStatus.NeedsHelp);

    public void UpdateDescription(string description) => Description = description;

    public UnitResult<Error> UpdateMainInfo(
        string fullName,
        string email,
        string description,
        PhoneNumber phoneNumber,
        int experienceYears)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return Error.Validation("volunteer.fullname.empty", "Full name cannot be empty");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return Error.Validation("volunteer.email.invalid", "Email is invalid");

        if (phoneNumber is null || string.IsNullOrWhiteSpace(phoneNumber.Value))
            return Error.Validation("volunteer.phone.empty", "Phone number cannot be empty");

        if (experienceYears < 0)
            return Error.Validation("volunteer.experience.negative", "Experience cannot be negative");

        FullName = fullName.Trim();
        Email = email.Trim();
        Description = description?.Trim() ?? string.Empty;
        PhoneNumber = phoneNumber;
        ExperienceYears = experienceYears;

        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> UpdateSocialNetworks(IEnumerable<SocialNetwork> socialNetworks)
    {
        var list = socialNetworks?.ToList() ?? [];

        if (list.Count != list.Distinct().Count())
            return Error.Validation("volunteer.socialnetwork.duplicate", "Duplicate social networks in the list");

        _socialNetworks.Clear();
        _socialNetworks.AddRange(list);
        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> UpdateRequisites(IEnumerable<Requisite> requisites)
    {
        var list = requisites?.ToList() ?? [];

        if (list.Count != list.Distinct().Count())
            return Error.Validation("volunteer.requisite.duplicate", "Duplicate requisites in the list");

        _requisites.Clear();
        _requisites.AddRange(list);
        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> AddSocialNetwork(SocialNetwork socialNetwork)
    {
        if (socialNetwork is null)
            return Error.Validation("volunteer.socialnetwork.null", "Social network cannot be null");

        if (_socialNetworks.Contains(socialNetwork))
            return Error.Validation("volunteer.socialnetwork.duplicate", "This social network was already added");

        _socialNetworks.Add(socialNetwork);
        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> AddRequisite(Requisite requisite)
    {
        if (requisite is null)
            return Error.Validation("volunteer.requisite.null", "Requisite cannot be null");

        if (_requisites.Contains(requisite))
            return Error.Validation("volunteer.requisite.duplicate", "This requisite was already added");

        _requisites.Add(requisite);
        return UnitResult.Success<Error>();
    }

    public const int FirstPetPosition = 1;

    public UnitResult<Error> AddPet(Pet pet)
    {
        if (pet is null)
            return Error.Validation("volunteer.pet.null", "Pet cannot be null");

        if (_pets.Any(p => p.Id == pet.Id))
            return Error.Validation("volunteer.pet.duplicate", "This pet was already added");

        var nextPosition = GetActivePets().Count + FirstPetPosition;
        pet.SetPosition(nextPosition);
        _pets.Add(pet);

        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> RemovePet(Guid petId)
    {
        var pet = _pets.FirstOrDefault(p => p.Id == petId && !p.IsDeleted);
        if (pet is null)
            return Error.NotFound("volunteer.pet.notfound", "Pet not found");

        var deleteResult = pet.Delete();
        if (deleteResult.IsFailure)
            return deleteResult;

        RecalculatePositions();
        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> MovePetPosition(Guid petId, int newPosition)
    {
        var activePets = GetActivePetsOrdered();
        if (activePets.Count == 0)
            return Error.Validation("volunteer.pets.empty", "Volunteer has no active pets");

        if (newPosition < FirstPetPosition || newPosition > activePets.Count)
            return Error.Validation("pet.position.invalid", "Pet position is out of range");

        var pet = activePets.FirstOrDefault(p => p.Id == petId);
        if (pet is null)
            return Error.NotFound("volunteer.pet.notfound", "Pet not found");

        var oldPosition = pet.Position;
        if (oldPosition == newPosition)
            return UnitResult.Success<Error>();

        if (oldPosition < newPosition)
        {
            foreach (var otherPet in activePets.Where(p => p.Id != petId))
            {
                if (otherPet.Position > oldPosition && otherPet.Position <= newPosition)
                    otherPet.SetPosition(otherPet.Position - 1);
            }
        }
        else
        {
            foreach (var otherPet in activePets.Where(p => p.Id != petId))
            {
                if (otherPet.Position >= newPosition && otherPet.Position < oldPosition)
                    otherPet.SetPosition(otherPet.Position + 1);
            }
        }

        pet.SetPosition(newPosition);
        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> MovePetToStart(Guid petId) => MovePetPosition(petId, FirstPetPosition);

    public UnitResult<Error> MovePetToEnd(Guid petId)
    {
        var count = GetActivePets().Count;
        if (count == 0)
            return Error.Validation("volunteer.pets.empty", "Volunteer has no active pets");

        return MovePetPosition(petId, count);
    }

    private List<Pet> GetActivePets() => _pets.Where(p => !p.IsDeleted).ToList();

    private List<Pet> GetActivePetsOrdered() =>
        GetActivePets().OrderBy(p => p.Position).ToList();

    private void RecalculatePositions()
    {
        var activePets = GetActivePetsOrdered();
        for (var index = 0; index < activePets.Count; index++)
            activePets[index].SetPosition(index + FirstPetPosition);
    }

    public override UnitResult<Error> Delete()
    {
        var result = base.Delete();
        if (result.IsFailure)
            return result;

        foreach (var pet in _pets.Where(p => !p.IsDeleted))
        {
            var petDeleteResult = pet.Delete();
            if (petDeleteResult.IsFailure)
                return petDeleteResult;
        }

        return UnitResult.Success<Error>();
    }

    public override UnitResult<Error> Restore()
    {
        var result = base.Restore();
        if (result.IsFailure)
            return result;

        foreach (var pet in _pets.Where(p => p.IsDeleted))
        {
            var petRestoreResult = pet.Restore();
            if (petRestoreResult.IsFailure)
                return petRestoreResult;
        }

        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> HardDelete()
    {
        if (!IsDeleted)
            return Error.Validation("volunteer.harddelete.not.softdeleted", "Volunteer must be soft deleted before hard delete");

        return UnitResult.Success<Error>();
    }
}