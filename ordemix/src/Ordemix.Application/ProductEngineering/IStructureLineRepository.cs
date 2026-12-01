using Ordemix.Domain.ProductEngineering;

namespace Ordemix.Application.ProductEngineering;

public interface IStructureLineRepository
{
    Task AddAsync(StructureLine line, CancellationToken cancellationToken);

    Task<StructureLine?> FindAsync(Guid parentItemId, Guid componentItemId, CancellationToken cancellationToken);

    Task<IReadOnlyList<StructureLine>> ListAsync(CancellationToken cancellationToken);

    Task DeleteAsync(StructureLine line, CancellationToken cancellationToken);

    Task DeleteForParentAsync(Guid parentItemId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
