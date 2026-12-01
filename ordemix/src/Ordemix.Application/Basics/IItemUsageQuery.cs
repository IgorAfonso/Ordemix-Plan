namespace Ordemix.Application.Basics;

public interface IItemUsageQuery
{
    Task<bool> IsReferencedByCurrentStructureOrOpenOrderAsync(Guid itemId, CancellationToken cancellationToken);
}
