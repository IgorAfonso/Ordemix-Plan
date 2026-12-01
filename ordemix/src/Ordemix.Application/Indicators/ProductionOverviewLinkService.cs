using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Application.Indicators;

public sealed record ProductionOverviewModel(
    int DraftCount,
    int ReleasedCount,
    int InProductionCount,
    int CompletedCount,
    int CancelledCount,
    int OpenCount,
    decimal PlannedQuantity,
    decimal ProducedQuantity,
    decimal Difference);

public sealed class ProductionOverviewLinkService(IProductionOrderRepository orders)
{
    public async Task<ProductionOverviewModel> GetAsync(CancellationToken cancellationToken)
    {
        var rows = await orders.ListAmountsAsync(cancellationToken);
        var draft = rows.Count(row => row.Status == OrderStatus.Draft);
        var released = rows.Count(row => row.Status == OrderStatus.Released);
        var inProduction = rows.Count(row => row.Status == OrderStatus.InProduction);
        var completed = rows.Count(row => row.Status == OrderStatus.Completed);
        var cancelled = rows.Count(row => row.Status == OrderStatus.Cancelled);
        var counted = rows.Where(row => row.Status != OrderStatus.Cancelled).ToArray();
        var planned = counted.Sum(row => row.Planned);
        var produced = counted.Sum(row => row.Produced);
        return new ProductionOverviewModel(
            draft,
            released,
            inProduction,
            completed,
            cancelled,
            draft + released,
            planned,
            produced,
            produced - planned);
    }
}
