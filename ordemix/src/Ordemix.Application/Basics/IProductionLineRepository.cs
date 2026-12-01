using Ordemix.Domain.Basics;

namespace Ordemix.Application.Basics;

public interface IProductionLineRepository
{
    Task AddAsync(ProductionLine line, CancellationToken cancellationToken);

    Task<ProductionLine?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductionLine>> SearchAsync(string? term, int limit, CancellationToken cancellationToken);

    Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken);

    Task DeleteAsync(ProductionLine line, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
