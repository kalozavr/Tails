using CSharpFunctionalExtensions;

namespace Tails.Domain.Shared;

public abstract class SoftDeletableEntity : Entity<Guid>, ISoftDeletable
{
    public bool IsDeleted { get; protected set; }
    public DateTime? DeletionDate { get; protected set; }

    protected SoftDeletableEntity() { }

    protected SoftDeletableEntity(Guid id) : base(id) { }

    public virtual UnitResult<Error> Delete()
    {
        if (IsDeleted)
            return Error.Conflict("entity.already.deleted", "Entity is already deleted");

        IsDeleted = true;
        DeletionDate = DateTime.UtcNow;
        return UnitResult.Success<Error>();
    }

    public virtual UnitResult<Error> Restore()
    {
        if (!IsDeleted)
            return Error.Validation("entity.not.deleted", "Entity is not deleted");

        IsDeleted = false;
        DeletionDate = null;
        return UnitResult.Success<Error>();
    }
}