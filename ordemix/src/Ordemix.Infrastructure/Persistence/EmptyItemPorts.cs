using Ordemix.Application.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class EmptyItemUsageQuery : IItemUsageQuery
{
    public Task<bool> IsReferencedByCurrentStructureOrOpenOrderAsync(Guid itemId, CancellationToken cancellationToken) =>
        Task.FromResult(false);
}

public sealed class EmptyManufacturedStructurePort : IManufacturedStructurePort
{
    public Task RemoveCurrentStructureAsync(Guid parentItemId, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
