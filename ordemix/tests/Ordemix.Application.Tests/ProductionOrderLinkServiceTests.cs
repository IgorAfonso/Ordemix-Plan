using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.Tests;

public class ProductionOrderLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
    private static readonly Guid OtherCompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000002");

    [Fact]
    public async Task Draft_receives_an_op_code_and_an_empty_copy_when_there_is_no_structure()
    {
        var product = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var orders = new FakeOrders();
        var service = Service(orders, Items(product), new FakeLines([]), new FakeSource());

        var result = await service.CreateAsync(new CreateOrderCommand(product.Id, 10m, null), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.StartsWith("OP-", result.Value!.Code, StringComparison.Ordinal);
        Assert.Equal("Draft", result.Value.Status);
        Assert.Equal(0m, result.Value.ProducedQuantity);
        Assert.Empty(result.Value.Structure);
    }

    [Fact]
    public async Task Release_requires_an_active_line_and_keeps_the_frozen_copy()
    {
        var product = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var line = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var source = new FakeSource
        {
            Children =
            [
                new StructureComponentNode(Guid.CreateVersion7(), "CP-01", "Parafuso", ItemType.Component, "un", 4m, [])
            ]
        };
        var orders = new FakeOrders();
        var service = Service(orders, Items(product), Lines(line), source);

        var created = await service.CreateAsync(new CreateOrderCommand(product.Id, 10m, line.Id), CancellationToken.None);
        Assert.Equal("CP-01", Assert.Single(created.Value!.Structure).Code);

        source.Children = [new StructureComponentNode(Guid.CreateVersion7(), "CP-99", "Outro", ItemType.Component, "un", 1m, [])];
        var released = await service.ReleaseAsync(created.Value.Id, CancellationToken.None);
        var reread = await service.GetAsync(created.Value.Id, CancellationToken.None);

        Assert.Equal("Released", released.Value!.Status);
        Assert.Equal("CP-01", Assert.Single(reread.Value!.Structure).Code);
    }

    [Fact]
    public async Task Release_refuses_an_inactive_line()
    {
        var product = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var line = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var orders = new FakeOrders();
        var service = Service(orders, Items(product), Lines(line), new FakeSource());
        var created = await service.CreateAsync(new CreateOrderCommand(product.Id, 10m, line.Id), CancellationToken.None);
        line.Deactivate();

        var released = await service.ReleaseAsync(created.Value!.Id, CancellationToken.None);

        Assert.Equal("O registro está inativo.", released.Detail);
        Assert.Equal(400, released.StatusCode);
    }

    [Fact]
    public async Task Create_refuses_an_inactive_item_and_a_non_manufactured_item()
    {
        var inactive = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        inactive.Deactivate();
        var component = Item.Create(Guid.CreateVersion7(), CompanyId, "CP-01", "Parafuso", ItemType.Component, "un").Value!;
        var service = Service(new FakeOrders(), Items(inactive, component), new FakeLines([]), new FakeSource());

        var inactiveResult = await service.CreateAsync(new CreateOrderCommand(inactive.Id, 10m, null), CancellationToken.None);
        var componentResult = await service.CreateAsync(new CreateOrderCommand(component.Id, 10m, null), CancellationToken.None);

        Assert.Equal("O registro está inativo.", inactiveResult.Detail);
        Assert.Equal("Só produto fabricado pode receber ordem.", componentResult.Detail);
    }

    [Fact]
    public async Task Draft_can_change_the_planned_quantity_and_another_company_order_is_missing()
    {
        var product = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var orders = new FakeOrders();
        var service = Service(orders, Items(product), new FakeLines([]), new FakeSource());
        var created = await service.CreateAsync(new CreateOrderCommand(product.Id, 10m, null), CancellationToken.None);

        var updated = await service.UpdateAsync(created.Value!.Id, new UpdateOrderCommand(product.Id, 12m, null), CancellationToken.None);
        Assert.Equal(12m, updated.Value!.PlannedQuantity);
        Assert.Equal("Draft", updated.Value.Status);

        var foreign = ProductionOrder.OpenDraft(
            Guid.CreateVersion7(), OtherCompanyId, product.Id, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un",
            1m, null, null, null, DateTime.UtcNow).Value!;
        foreign.AssignCode("OP-000099");
        orders.Stored.Add(new StoredOrder(foreign, []));

        var hidden = await service.GetAsync(foreign.Id, CancellationToken.None);
        Assert.Equal(404, hidden.StatusCode);
        Assert.Equal("Registro não encontrado.", hidden.Detail);
    }

    private static ProductionOrderLinkService Service(
        FakeOrders orders,
        FakeItems items,
        FakeLines lines,
        FakeSource source) =>
        new(orders, items, lines, source, new FixedUser(CompanyId));

    private static FakeItems Items(params Item[] items) => new(items);
    private static FakeLines Lines(params ProductionLine[] lines) => new(lines);

    private sealed class FixedUser(Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = Guid.CreateVersion7();
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class FakeItems(IEnumerable<Item> items) : IItemRepository
    {
        public List<Item> Items { get; } = items.ToList();
        public Task AddAsync(Item item, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<Item?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Items.FirstOrDefault(item => item.Id == id));
        public Task<IReadOnlyList<Item>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Item>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(Item item, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeLines(IEnumerable<ProductionLine> lines) : IProductionLineRepository
    {
        public List<ProductionLine> Lines { get; } = lines.ToList();
        public Task AddAsync(ProductionLine line, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ProductionLine?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Lines.FirstOrDefault(line => line.Id == id));
        public Task<IReadOnlyList<ProductionLine>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionLine>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(ProductionLine line, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeSource : IProductStructureSource
    {
        public IReadOnlyList<StructureComponentNode> Children { get; set; } = [];
        public Task<IReadOnlyList<StructureComponentNode>> ReadChildrenAsync(Guid parentItemId, CancellationToken cancellationToken) =>
            Task.FromResult(Children);
    }

    internal sealed class FakeOrders : IProductionOrderRepository
    {
        public List<StoredOrder> Stored { get; } = [];
        public bool OpenOnLine { get; set; }
        public bool ThrowOnSave { get; set; }
        private int _next = 1;

        public Task AddAsync(ProductionOrder order, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken)
        {
            order.AssignCode(CompanyCounter.FormatOrderCode(_next++));
            Stored.Add(new StoredOrder(order, components.ToList()));
            return Task.CompletedTask;
        }

        public Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Stored.FirstOrDefault(stored => stored.Order.Id == id));

        public Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ProductionOrder>>(Stored.Select(stored => stored.Order).Take(limit).ToList());

        public Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken)
        {
            var index = Stored.FindIndex(stored => stored.Order.Id == orderId);
            if (index >= 0)
                Stored[index] = new StoredOrder(Stored[index].Order, components.ToList());
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            if (ThrowOnSave)
                throw new OrderConcurrencyException();
            return Task.CompletedTask;
        }

        public Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(OpenOnLine);

        public Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<OrderAmount>>(Stored.Select(stored =>
                new OrderAmount(stored.Order.Status, stored.Order.PlannedQuantity.Value, stored.Order.ProducedQuantity.Value)).ToList());
    }
}
