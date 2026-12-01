namespace Ordemix.Application.Basics;

public sealed record ProductionLineModel(Guid Id, string Code, string Name, bool IsActive);

public sealed record CreateProductionLineCommand(string? Code, string? Name);

public sealed record UpdateProductionLineCommand(string? Code, string? Name);

public sealed record ProductionResourceModel(Guid Id, Guid ProductionLineId, string Code, string Name, bool IsActive);

public sealed record CreateProductionResourceCommand(Guid ProductionLineId, string? Code, string? Name);

public sealed record UpdateProductionResourceCommand(Guid ProductionLineId, string? Code, string? Name);
