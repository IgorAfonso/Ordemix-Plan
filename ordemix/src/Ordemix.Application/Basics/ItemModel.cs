namespace Ordemix.Application.Basics;

public sealed record ItemModel(
    Guid Id,
    string Code,
    string Name,
    string Type,
    string UnitOfMeasure,
    bool IsActive);
