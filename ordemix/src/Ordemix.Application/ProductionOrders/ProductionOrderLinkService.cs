using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Application.ProductEngineering;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.ProductionOrders;

public sealed class ProductionOrderLinkService(
    IProductionOrderRepository orders,
    IItemRepository items,
    IProductionLineRepository lines,
    IProductStructureSource structures,
    ICurrentUser currentUser)
{
    public const int SearchLimit = 50;

    public async Task<OperationResult<OrderDetailModel>> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var product = await AcceptProductAsync(command.ItemId, cancellationToken);
        if (product.Refusal is DomainRefusal refusal)
            return Refuse<OrderDetailModel>(refusal);

        var line = await AcceptLineAsync(command.ProductionLineId, cancellationToken);
        if (line.Refusal is DomainRefusal lineRefusal)
            return Refuse<OrderDetailModel>(lineRefusal);

        var draft = ProductionOrder.OpenDraft(
            Guid.CreateVersion7(),
            currentUser.CompanyId,
            product.Item!.Id,
            product.Item.Code,
            product.Item.Name,
            product.Item.Type,
            product.Item.UnitOfMeasure,
            command.PlannedQuantity,
            line.Line?.Id,
            line.Line?.Code,
            line.Line?.Name,
            DateTime.UtcNow);
        if (!draft.Succeeded)
            return Refuse<OrderDetailModel>(draft.Refusal!.Value);

        var order = draft.Value!;
        var frozen = await FreezeAsync(order.Id, product.Item.Id, cancellationToken);
        await orders.AddAsync(order, frozen, cancellationToken);
        return OperationResult<OrderDetailModel>.Success(ToDetail(order, frozen), "Ordem criada.");
    }

    public async Task<OperationResult<IReadOnlyList<OrderSummaryModel>>> SearchAsync(string? term, CancellationToken cancellationToken)
    {
        var found = await orders.SearchAsync(term, SearchLimit, cancellationToken);
        IReadOnlyList<OrderSummaryModel> visible = found
            .Where(order => order.CompanyId == currentUser.CompanyId)
            .Select(order => ToSummary(order))
            .ToList();
        return OperationResult<IReadOnlyList<OrderSummaryModel>>.Success(visible, "Ordens consultadas.");
    }

    public async Task<OperationResult<OrderDetailModel>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var stored = await FindOwnedAsync(id, cancellationToken);
        if (stored is null)
            return Refuse<OrderDetailModel>(DomainRefusal.NotFound);

        return OperationResult<OrderDetailModel>.Success(ToDetail(stored.Order, stored.Components), "Ordem consultada.");
    }

    public async Task<OperationResult<OrderDetailModel>> UpdateAsync(
        Guid id,
        UpdateOrderCommand command,
        CancellationToken cancellationToken)
    {
        var stored = await FindOwnedAsync(id, cancellationToken);
        if (stored is null)
            return Refuse<OrderDetailModel>(DomainRefusal.NotFound);

        var product = await AcceptProductAsync(command.ItemId, cancellationToken);
        if (product.Refusal is DomainRefusal refusal)
            return Refuse<OrderDetailModel>(refusal);

        var line = await AcceptLineAsync(command.ProductionLineId, cancellationToken);
        if (line.Refusal is DomainRefusal lineRefusal)
            return Refuse<OrderDetailModel>(lineRefusal);

        var order = stored.Order;
        var previousItemId = order.ItemId;
        var changed = order.ReviseDraft(
            product.Item!.Id,
            product.Item.Code,
            product.Item.Name,
            product.Item.Type,
            product.Item.UnitOfMeasure,
            command.PlannedQuantity,
            line.Line?.Id,
            line.Line?.Code,
            line.Line?.Name);
        if (changed is DomainRefusal draftRefusal)
            return Refuse<OrderDetailModel>(draftRefusal);

        var components = stored.Components;
        if (previousItemId != product.Item.Id)
        {
            components = await FreezeAsync(order.Id, product.Item.Id, cancellationToken);
            await orders.ReplaceComponentsAsync(order.Id, components, cancellationToken);
        }

        await orders.SaveChangesAsync(cancellationToken);
        return OperationResult<OrderDetailModel>.Success(ToDetail(order, components), "Ordem atualizada.");
    }

    public async Task<OperationResult<OrderDetailModel>> ReleaseAsync(Guid id, CancellationToken cancellationToken)
    {
        var stored = await FindOwnedAsync(id, cancellationToken);
        if (stored is null)
            return Refuse<OrderDetailModel>(DomainRefusal.NotFound);

        var order = stored.Order;
        if (order.ProductionLineId is Guid lineId)
        {
            var line = await lines.FindAsync(lineId, cancellationToken);
            if (line is null || line.CompanyId != currentUser.CompanyId || !line.IsActive)
                return Refuse<OrderDetailModel>(DomainRefusal.InactiveRecord);
        }

        if (order.Release() is DomainRefusal refusal)
            return Refuse<OrderDetailModel>(refusal);

        await orders.SaveChangesAsync(cancellationToken);
        return OperationResult<OrderDetailModel>.Success(ToDetail(order, stored.Components), "Ordem liberada.");
    }

    private async Task<IReadOnlyList<FrozenComponent>> FreezeAsync(Guid orderId, Guid itemId, CancellationToken cancellationToken)
    {
        var children = await structures.ReadChildrenAsync(itemId, cancellationToken);
        var frozen = new List<FrozenComponent>();
        Append(orderId, children, null, frozen);
        return frozen;
    }

    private static void Append(
        Guid orderId,
        IReadOnlyList<StructureComponentNode> children,
        Guid? parentFrozenId,
        List<FrozenComponent> target)
    {
        foreach (var child in children)
        {
            var quantity = Quantity.CreatePositive(child.Quantity);
            if (!quantity.Succeeded)
                continue;

            var id = Guid.CreateVersion7();
            target.Add(FrozenComponent.Create(
                id,
                orderId,
                parentFrozenId,
                child.Code,
                child.Name,
                child.Type,
                child.UnitOfMeasure,
                quantity.Value));
            Append(orderId, child.Children, id, target);
        }
    }

    private async Task<(Item? Item, DomainRefusal? Refusal)> AcceptProductAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var item = await items.FindAsync(itemId, cancellationToken);
        if (item is null || item.CompanyId != currentUser.CompanyId)
            return (null, DomainRefusal.NotFound);
        if (!item.IsActive)
            return (null, DomainRefusal.InactiveRecord);
        if (item.Type != ItemType.ManufacturedProduct)
            return (null, DomainRefusal.NotManufacturedProduct);

        return (item, null);
    }

    private async Task<(ProductionLine? Line, DomainRefusal? Refusal)> AcceptLineAsync(Guid? lineId, CancellationToken cancellationToken)
    {
        if (lineId is not Guid id)
            return (null, null);

        var line = await lines.FindAsync(id, cancellationToken);
        if (line is null || line.CompanyId != currentUser.CompanyId)
            return (null, DomainRefusal.NotFound);
        if (!line.IsActive)
            return (null, DomainRefusal.InactiveRecord);

        return (line, null);
    }

    private async Task<StoredOrder?> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var stored = await orders.FindAsync(id, cancellationToken);
        if (stored is null || stored.Order.CompanyId != currentUser.CompanyId)
            return null;

        return stored;
    }

    private static OperationResult<T> Refuse<T>(DomainRefusal refusal) =>
        OperationResult<T>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));

    private static OrderSummaryModel ToSummary(ProductionOrder order) => new(
        order.Id,
        order.Code,
        order.Status.ToString(),
        new OrderProductModel(order.ItemId, order.ProductCode, order.ProductName, order.ProductType.ToString(), order.ProductUnit),
        order.ProductionLineId is Guid lineId && order.LineCode is not null && order.LineName is not null
            ? new OrderLineModel(lineId, order.LineCode, order.LineName)
            : null,
        order.PlannedQuantity.Value,
        order.ProducedQuantity.Value,
        order.Difference);

    private static OrderDetailModel ToDetail(ProductionOrder order, IReadOnlyList<FrozenComponent> components)
    {
        var summary = ToSummary(order);
        return new OrderDetailModel(
            summary.Id,
            summary.Code,
            summary.Status,
            summary.Product,
            summary.Line,
            summary.PlannedQuantity,
            summary.ProducedQuantity,
            summary.Difference,
            BuildTree(components, null));
    }

    private static IReadOnlyList<StructureNodeModel> BuildTree(IReadOnlyList<FrozenComponent> components, Guid? parentId) =>
        components
            .Where(component => component.ParentFrozenComponentId == parentId)
            .Select(component => new StructureNodeModel(
                component.Code,
                component.Name,
                component.Type.ToString(),
                component.UnitOfMeasure,
                component.Quantity.Value,
                BuildTree(components, component.Id)))
            .ToList();
}
