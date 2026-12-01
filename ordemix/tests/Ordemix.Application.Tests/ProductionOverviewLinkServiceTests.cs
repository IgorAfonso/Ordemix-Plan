using Ordemix.Application.Indicators;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.Tests;

public class ProductionOverviewLinkServiceTests
{
    [Fact]
    public async Task Counts_and_sums_ignore_cancelled_orders_and_open_count_is_draft_plus_released()
    {
        var orders = new Amounts(
            new OrderAmount(OrderStatus.Draft, 10m, 0m),
            new OrderAmount(OrderStatus.Released, 5m, 0m),
            new OrderAmount(OrderStatus.InProduction, 8m, 3m),
            new OrderAmount(OrderStatus.Completed, 2m, 2m),
            new OrderAmount(OrderStatus.Cancelled, 100m, 0m));
        var service = new ProductionOverviewLinkService(orders);

        var overview = await service.GetAsync(CancellationToken.None);

        Assert.Equal(1, overview.DraftCount);
        Assert.Equal(1, overview.ReleasedCount);
        Assert.Equal(1, overview.InProductionCount);
        Assert.Equal(1, overview.CompletedCount);
        Assert.Equal(1, overview.CancelledCount);
        Assert.Equal(2, overview.OpenCount);
        Assert.Equal(25m, overview.PlannedQuantity);
        Assert.Equal(5m, overview.ProducedQuantity);
        Assert.Equal(-20m, overview.Difference);
    }

    private sealed class Amounts(params OrderAmount[] rows) : IProductionOrderRepository
    {
        public Task AddAsync(ProductionOrder order, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<StoredOrder?>(null);
        public Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionOrder>>([]);
        public Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<OrderAmount>>(rows);
    }
}
