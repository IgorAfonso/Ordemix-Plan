using Ordemix.Application.Common;
using Ordemix.Application.ProductionExecution;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.Tests;

public class ProductionExecutionLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");

    [Fact]
    public async Task First_total_moves_to_in_production_and_a_smaller_positive_total_stays_there()
    {
        var (service, order) = ReleasedOrder();

        var first = await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(4m, 0m), CancellationToken.None);
        var reduced = await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(2m, 4m), CancellationToken.None);

        Assert.Equal("InProduction", first.Value!.Status);
        Assert.Equal(4m, first.Value.ProducedQuantity);
        Assert.Equal("InProduction", reduced.Value!.Status);
        Assert.Equal(2m, reduced.Value.ProducedQuantity);
    }

    [Fact]
    public async Task Reducing_to_zero_is_refused_and_the_status_stays()
    {
        var (service, order) = ReleasedOrder();
        await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(4m, 0m), CancellationToken.None);

        var refused = await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(0m, 4m), CancellationToken.None);

        Assert.Equal("A quantidade produzida deve continuar maior que zero.", refused.Detail);
        Assert.Equal("InProduction", order.Status.ToString());
        Assert.Equal(4m, order.ProducedQuantity.Value);
    }

    [Fact]
    public async Task Complete_and_cancel_follow_the_status_machine()
    {
        var (service, order) = ReleasedOrder();
        var cancelledTooSoon = await service.CancelAsync(order.Id, CancellationToken.None);
        Assert.True(cancelledTooSoon.Succeeded);
        Assert.Equal("Cancelled", cancelledTooSoon.Value!.Status);

        var (runningService, running) = ReleasedOrder();
        await runningService.ReportProducedAsync(running.Id, new ProducedQuantityCommand(3m, 0m), CancellationToken.None);
        var completed = await runningService.CompleteAsync(running.Id, CancellationToken.None);
        var cancelAfter = await runningService.CancelAsync(running.Id, CancellationToken.None);

        Assert.Equal("Completed", completed.Value!.Status);
        Assert.Equal("A situação da ordem não permite esta operação.", cancelAfter.Detail);
    }

    [Fact]
    public async Task A_stale_expected_quantity_and_a_concurrency_conflict_use_the_same_refusal()
    {
        var (service, order, orders) = ReleasedOrderWithRepository();
        await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(4m, 0m), CancellationToken.None);

        var stale = await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(6m, 0m), CancellationToken.None);
        Assert.Equal(409, stale.StatusCode);
        Assert.Equal("A quantidade produzida foi alterada por outra gravação. Consulte a ordem novamente.", stale.Detail);
        Assert.Equal(4m, order.ProducedQuantity.Value);

        orders.ThrowOnSave = true;
        var conflict = await service.ReportProducedAsync(order.Id, new ProducedQuantityCommand(5m, 4m), CancellationToken.None);
        Assert.Equal(409, conflict.StatusCode);
        Assert.Equal(stale.Detail, conflict.Detail);
    }

    private static (ProductionExecutionLinkService Service, ProductionOrder Order) ReleasedOrder()
    {
        var (service, order, _) = ReleasedOrderWithRepository();
        return (service, order);
    }

    private static (ProductionExecutionLinkService Service, ProductionOrder Order, MemoryOrders Orders) ReleasedOrderWithRepository()
    {
        var order = ProductionOrder.OpenDraft(
            Guid.CreateVersion7(), CompanyId, Guid.CreateVersion7(), "PA-01", "Mesa", ItemType.ManufacturedProduct, "un",
            10m, Guid.CreateVersion7(), "LN-01", "Montagem", DateTime.UtcNow).Value!;
        order.AssignCode("OP-000001");
        Assert.Null(order.Release());
        var orders = new MemoryOrders(order);
        var service = new ProductionExecutionLinkService(orders, new FixedUser(CompanyId));
        return (service, order, orders);
    }

    private sealed class FixedUser(Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = Guid.CreateVersion7();
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class MemoryOrders(ProductionOrder order) : IProductionOrderRepository
    {
        private readonly StoredOrder _stored = new(order, []);
        public bool ThrowOnSave { get; set; }

        public Task AddAsync(ProductionOrder added, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<StoredOrder?>(id == order.Id ? _stored : null);
        public Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionOrder>>([]);
        public Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            if (ThrowOnSave)
                throw new OrderConcurrencyException();
            return Task.CompletedTask;
        }
        public Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<OrderAmount>>([]);
    }
}
