namespace Ordemix.Application.ProductEngineering;

public sealed record StructureNodeModel(
    string Code,
    string Name,
    string Type,
    string UnitOfMeasure,
    decimal Quantity,
    IReadOnlyList<StructureNodeModel> Components);
