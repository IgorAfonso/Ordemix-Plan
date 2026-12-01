using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.ProductionOrders;

public sealed record StoredOrder(ProductionOrder Order, IReadOnlyList<FrozenComponent> Components);

public sealed record OrderAmount(OrderStatus Status, decimal Planned, decimal Produced);

public interface IProductionOrderRepository
{
    Task AddAsync(ProductionOrder order, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken);

    Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken);

    Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken);
}
