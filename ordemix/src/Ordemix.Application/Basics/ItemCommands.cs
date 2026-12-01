namespace Ordemix.Application.Basics;

public sealed record CreateItemCommand(string? Code, string? Name, string? Type, string? UnitOfMeasure);

public sealed record UpdateItemCommand(string? Code, string? Name, string? Type, string? UnitOfMeasure);
