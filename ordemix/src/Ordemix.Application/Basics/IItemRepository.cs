using Ordemix.Domain.Basics;

namespace Ordemix.Application.Basics;

public interface IItemRepository
{
    Task AddAsync(Item item, CancellationToken cancellationToken);

    Task<Item?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Item>> SearchAsync(string? term, int limit, CancellationToken cancellationToken);

    Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken);

    Task DeleteAsync(Item item, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
