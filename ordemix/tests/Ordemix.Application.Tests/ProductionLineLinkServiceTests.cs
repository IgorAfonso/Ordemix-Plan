using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.Tests;

public class ProductionLineLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");

    [Theory]
    [InlineData(true)]
    public async Task Open_orders_block_deactivation_and_deletion(bool open)
    {
        var line = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var orders = new OpenOrders(open);
        var service = Service(line, orders);

        var deactivated = await service.DeactivateAsync(line.Id, CancellationToken.None);
        var deleted = await service.DeleteAsync(line.Id, CancellationToken.None);

        Assert.Equal("A linha possui ordem em aberto e não pode ser inativada.", deactivated.Detail);
        Assert.Equal("O registro está em uso e não pode ser excluído.", deleted.Detail);
        Assert.True(line.IsActive);
    }

    [Fact]
    public async Task After_the_order_is_completed_or_cancelled_the_line_can_be_deactivated()
    {
        var line = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var service = Service(line, new OpenOrders(false));

        var deactivated = await service.DeactivateAsync(line.Id, CancellationToken.None);

        Assert.True(deactivated.Succeeded);
        Assert.False(line.IsActive);
    }

    private static ProductionLineLinkService Service(ProductionLine line, OpenOrders orders) =>
        new(new LineRepository(line), new EmptyResources(), new FixedUser(CompanyId), orders);

    private sealed class FixedUser(Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = Guid.CreateVersion7();
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class LineRepository(ProductionLine line) : IProductionLineRepository
    {
        public Task AddAsync(ProductionLine added, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ProductionLine?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<ProductionLine?>(id == line.Id ? line : null);
        public Task<IReadOnlyList<ProductionLine>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionLine>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(ProductionLine deleted, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class EmptyResources : IProductionResourceRepository
    {
        public Task AddAsync(ProductionResource resource, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ProductionResource?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<ProductionResource?>(null);
        public Task<IReadOnlyList<ProductionResource>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionResource>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> AnyOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(ProductionResource resource, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class OpenOrders(bool open) : IProductionOrderRepository
    {
        public Task AddAsync(ProductionOrder order, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<StoredOrder?>(null);
        public Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionOrder>>([]);
        public Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(open);
        public Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<OrderAmount>>([]);
    }
}
