using Ordemix.Domain.Basics;

namespace Ordemix.Application.Basics;

public interface IProductionResourceRepository
{
    Task AddAsync(ProductionResource resource, CancellationToken cancellationToken);

    Task<ProductionResource?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductionResource>> SearchAsync(string? term, int limit, CancellationToken cancellationToken);

    Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken);

    Task<bool> AnyOnLineAsync(Guid lineId, CancellationToken cancellationToken);

    Task DeleteAsync(ProductionResource resource, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
