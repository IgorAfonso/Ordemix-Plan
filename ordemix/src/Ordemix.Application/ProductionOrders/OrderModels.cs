using Ordemix.Application.ProductEngineering;

namespace Ordemix.Application.ProductionOrders;

public sealed record OrderProductModel(Guid ItemId, string Code, string Name, string Type, string UnitOfMeasure);

public sealed record OrderLineModel(Guid ProductionLineId, string Code, string Name);

public sealed record OrderSummaryModel(
    Guid Id,
    string Code,
    string Status,
    OrderProductModel Product,
    OrderLineModel? Line,
    decimal PlannedQuantity,
    decimal ProducedQuantity,
    decimal Difference);

public sealed record OrderDetailModel(
    Guid Id,
    string Code,
    string Status,
    OrderProductModel Product,
    OrderLineModel? Line,
    decimal PlannedQuantity,
    decimal ProducedQuantity,
    decimal Difference,
    IReadOnlyList<StructureNodeModel> Structure);

public sealed record CreateOrderCommand(Guid ItemId, decimal PlannedQuantity, Guid? ProductionLineId);

public sealed record UpdateOrderCommand(Guid ItemId, decimal PlannedQuantity, Guid? ProductionLineId);

public sealed record ProducedQuantityCommand(decimal ProducedQuantity, decimal ExpectedProducedQuantity);
