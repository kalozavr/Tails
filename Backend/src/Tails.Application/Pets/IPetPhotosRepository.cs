namespace Tails.Application.Pets;

public interface IPetPhotosRepository
{
    Task<IReadOnlyList<string>> GetAllStorageKeysAsync(CancellationToken cancellationToken = default);
}
