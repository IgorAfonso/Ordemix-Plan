using Ordemix.Domain.Basics;

namespace Ordemix.Application.ProductionOrders;

public sealed record StructureComponentNode(
    Guid ItemId,
    string Code,
    string Name,
    ItemType Type,
    string UnitOfMeasure,
    decimal Quantity,
    IReadOnlyList<StructureComponentNode> Children);

public interface IProductStructureSource
{
    Task<IReadOnlyList<StructureComponentNode>> ReadChildrenAsync(Guid parentItemId, CancellationToken cancellationToken);
}
