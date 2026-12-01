using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Domain.ProductionOrders;

public sealed class FrozenComponent
{
    private FrozenComponent()
    {
        Code = "";
        Name = "";
        UnitOfMeasure = "";
    }

    public Guid Id { get; private set; }
    public Guid ProductionOrderId { get; private set; }
    public Guid? ParentFrozenComponentId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public ItemType Type { get; private set; }
    public string UnitOfMeasure { get; private set; }
    public Quantity Quantity { get; private set; }

    public static FrozenComponent Create(
        Guid id,
        Guid productionOrderId,
        Guid? parentFrozenComponentId,
        string code,
        string name,
        ItemType type,
        string unitOfMeasure,
        Quantity quantity) => new()
    {
        Id = id,
        ProductionOrderId = productionOrderId,
        ParentFrozenComponentId = parentFrozenComponentId,
        Code = code,
        Name = name,
        Type = type,
        UnitOfMeasure = unitOfMeasure,
        Quantity = quantity
    };
}
