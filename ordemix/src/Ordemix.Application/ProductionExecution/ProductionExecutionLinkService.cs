using Ordemix.Application.Common;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Common;

namespace Ordemix.Application.ProductionExecution;

public sealed class ProductionExecutionLinkService(
    IProductionOrderRepository orders,
    ICurrentUser currentUser)
{
    public Task<OperationResult<OrderDetailModel>> ReportProducedAsync(
        Guid id,
        ProducedQuantityCommand command,
        CancellationToken cancellationToken) =>
        ChangeAsync(id, order =>
        {
            var next = Quantity.Create(command.ProducedQuantity);
            if (!next.Succeeded)
                return next.Refusal;
            var expected = Quantity.Create(command.ExpectedProducedQuantity);
            if (!expected.Succeeded)
                return expected.Refusal;

            return order.ReportProduced(next.Value, expected.Value);
        }, "Quantidade produzida informada.", cancellationToken);

    public Task<OperationResult<OrderDetailModel>> CompleteAsync(Guid id, CancellationToken cancellationToken) =>
        ChangeAsync(id, order => order.Complete(), "Ordem concluída.", cancellationToken);

    public Task<OperationResult<OrderDetailModel>> CancelAsync(Guid id, CancellationToken cancellationToken) =>
        ChangeAsync(id, order => order.Cancel(), "Ordem cancelada.", cancellationToken);

    private async Task<OperationResult<OrderDetailModel>> ChangeAsync(
        Guid id,
        Func<Domain.ProductionOrders.ProductionOrder, DomainRefusal?> change,
        string message,
        CancellationToken cancellationToken)
    {
        var stored = await orders.FindAsync(id, cancellationToken);
        if (stored is null || stored.Order.CompanyId != currentUser.CompanyId)
            return OperationResult<OrderDetailModel>.Failure(RefusalMessages.For(DomainRefusal.NotFound), 404);

        if (change(stored.Order) is DomainRefusal refusal)
            return OperationResult<OrderDetailModel>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));

        try
        {
            await orders.SaveChangesAsync(cancellationToken);
        }
        catch (OrderConcurrencyException)
        {
            return OperationResult<OrderDetailModel>.Failure(
                RefusalMessages.For(DomainRefusal.StaleProducedQuantity),
                RefusalMessages.StatusCode(DomainRefusal.StaleProducedQuantity));
        }

        var reloaded = await orders.FindAsync(id, cancellationToken) ?? stored;
        return OperationResult<OrderDetailModel>.Success(Map(reloaded), message);
    }

    private static OrderDetailModel Map(StoredOrder stored)
    {
        var order = stored.Order;
        return new OrderDetailModel(
            order.Id,
            order.Code,
            order.Status.ToString(),
            new OrderProductModel(order.ItemId, order.ProductCode, order.ProductName, order.ProductType.ToString(), order.ProductUnit),
            order.ProductionLineId is Guid lineId && order.LineCode is not null && order.LineName is not null
                ? new OrderLineModel(lineId, order.LineCode, order.LineName)
                : null,
            order.PlannedQuantity.Value,
            order.ProducedQuantity.Value,
            order.Difference,
            BuildTree(stored.Components, null));
    }

    private static IReadOnlyList<ProductEngineering.StructureNodeModel> BuildTree(
        IReadOnlyList<Domain.ProductionOrders.FrozenComponent> components,
        Guid? parentId) =>
        components
            .Where(component => component.ParentFrozenComponentId == parentId)
            .Select(component => new ProductEngineering.StructureNodeModel(
                component.Code,
                component.Name,
                component.Type.ToString(),
                component.UnitOfMeasure,
                component.Quantity.Value,
                BuildTree(components, component.Id)))
            .ToList();
}
