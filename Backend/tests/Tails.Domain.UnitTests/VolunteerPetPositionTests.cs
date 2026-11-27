using Xunit;
using Tails.Domain.Pets;
using Tails.Domain.Shared;
using Tails.Domain.Volunteers;

namespace Tails.Domain.UnitTests;

public class VolunteerPetPositionTests
{
    [Fact]
    public void AddPet_AssignsSequentialPositionsStartingFromOne()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(3);

        volunteer.AddPet(pets[0]);
        volunteer.AddPet(pets[1]);
        volunteer.AddPet(pets[2]);

        Assert.Equal([1, 2, 3], GetActivePositions(volunteer));
        Assert.True(HasUniqueSequentialPositions(volunteer));
    }

    [Fact]
    public void MovePetPosition_MovesFifthPetToSecondSlot_ShiftsOthersDown()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(5);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var fifthPetId = pets[4].Id;
        var result = volunteer.MovePetPosition(fifthPetId, 2);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, GetPetPosition(volunteer, fifthPetId));
        Assert.Equal([1, 2, 3, 4, 5], GetActivePositions(volunteer));
        Assert.True(HasUniqueSequentialPositions(volunteer));
    }

    [Fact]
    public void MovePetPosition_MovesSecondPetToFifthSlot_ShiftsOthersUp()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(5);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var secondPetId = pets[1].Id;
        var result = volunteer.MovePetPosition(secondPetId, 5);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, GetPetPosition(volunteer, secondPetId));
        Assert.Equal([1, 2, 3, 4, 5], GetActivePositions(volunteer));
    }

    [Fact]
    public void MovePetToStart_MovesPetToFirstPosition()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(4);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var lastPetId = pets[3].Id;
        var result = volunteer.MovePetToStart(lastPetId);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, GetPetPosition(volunteer, lastPetId));
        Assert.Equal([1, 2, 3, 4], GetActivePositions(volunteer));
    }

    [Fact]
    public void MovePetToEnd_MovesPetToLastPosition()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(4);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var firstPetId = pets[0].Id;
        var result = volunteer.MovePetToEnd(firstPetId);

        Assert.True(result.IsSuccess);
        Assert.Equal(4, GetPetPosition(volunteer, firstPetId));
        Assert.Equal([1, 2, 3, 4], GetActivePositions(volunteer));
    }

    [Fact]
    public void RemovePet_RecalculatesPositionsWithoutGaps()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(4);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var result = volunteer.RemovePet(pets[1].Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(3, volunteer.Pets.Count(p => !p.IsDeleted));
        Assert.Equal([1, 2, 3], GetActivePositions(volunteer));
        Assert.True(HasUniqueSequentialPositions(volunteer));
    }

    [Fact]
    public void MovePetPosition_ReturnsError_WhenPositionIsOutOfRange()
    {
        var volunteer = CreateVolunteer();
        var pets = CreatePets(3);
        foreach (var pet in pets)
            volunteer.AddPet(pet);

        var result = volunteer.MovePetPosition(pets[0].Id, 10);

        Assert.True(result.IsFailure);
    }

  private static Volunteer CreateVolunteer()
    {
        var phone = PhoneNumber.Create("+79001234567").Value;
        return Volunteer.Create(
            Guid.NewGuid(),
            "John Volunteer",
            "john@example.com",
            phone,
            experienceYears: 1).Value;
    }

    private static List<Pet> CreatePets(int count)
    {
        var phone = PhoneNumber.Create("+79007654321").Value;
        var address = Address.Create("Moscow", "Lenina", "10").Value;
        var speciesBreed = SpeciesBreed.Create(Guid.NewGuid(), Guid.NewGuid()).Value;

        var pets = new List<Pet>();
        for (var i = 0; i < count; i++)
        {
            var pet = Pet.Create(
                Guid.NewGuid(),
                $"Pet {i + 1}",
                speciesBreed,
                phone,
                address).Value;
            pets.Add(pet);
        }

        return pets;
    }

    private static List<int> GetActivePositions(Volunteer volunteer) =>
        volunteer.Pets
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.Position)
            .Select(p => p.Position)
            .ToList();

    private static int GetPetPosition(Volunteer volunteer, Guid petId) =>
        volunteer.Pets.First(p => p.Id == petId).Position;

    private static bool HasUniqueSequentialPositions(Volunteer volunteer)
    {
        var positions = GetActivePositions(volunteer);
        if (positions.Count == 0)
            return true;

        return positions.Distinct().Count() == positions.Count
               && positions.Min() == Volunteer.FirstPetPosition
               && positions.Max() == positions.Count
               && positions.SequenceEqual(Enumerable.Range(Volunteer.FirstPetPosition, positions.Count));
    }
}