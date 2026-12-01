using Microsoft.EntityFrameworkCore;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ProductionOrderRepository(OrdemixDbContext db) : IProductionOrderRepository
{
    public async Task AddAsync(ProductionOrder order, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
                var counter = await db.CompanyCounters.FirstOrDefaultAsync(
                    entry => entry.CompanyId == order.CompanyId && entry.Series == CompanyCounter.ProductionOrderSeries,
                    cancellationToken);
                if (counter is null)
                {
                    counter = CompanyCounter.Start(order.CompanyId, CompanyCounter.ProductionOrderSeries);
                    db.CompanyCounters.Add(counter);
                }

                order.AssignCode(CompanyCounter.FormatOrderCode(counter.TakeNext()));
                db.ProductionOrders.Add(order);
                db.FrozenComponents.AddRange(components);
                await db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return;
            }
            catch (DbUpdateConcurrencyException) when (attempt < 2)
            {
                db.ChangeTracker.Clear();
            }
        }

        throw new OrderConcurrencyException();
    }

    public async Task<StoredOrder?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await db.ProductionOrders.FirstOrDefaultAsync(
            entry => entry.Id == id && entry.CompanyId == db.CurrentCompanyId,
            cancellationToken);
        if (order is null)
            return null;

        var components = await db.FrozenComponents
            .Where(component => component.ProductionOrderId == order.Id)
            .ToListAsync(cancellationToken);
        return new StoredOrder(order, components);
    }

    public async Task<IReadOnlyList<ProductionOrder>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
    {
        var query = db.ProductionOrders.Where(order => order.CompanyId == db.CurrentCompanyId);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var code = term.Trim().ToUpperInvariant();
            var name = term.Trim().ToLowerInvariant();
            query = query.Where(order => order.Code.ToUpper().Contains(code) || order.ProductName.ToLower().Contains(name));
        }

        return await query.OrderByDescending(order => order.Id).Take(limit).ToListAsync(cancellationToken);
    }

    public async Task ReplaceComponentsAsync(Guid orderId, IReadOnlyList<FrozenComponent> components, CancellationToken cancellationToken)
    {
        var existing = await db.FrozenComponents
            .Where(component => component.ProductionOrderId == orderId)
            .ToListAsync(cancellationToken);
        db.FrozenComponents.RemoveRange(existing);
        db.FrozenComponents.AddRange(components);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new OrderConcurrencyException(exception);
        }
    }

    public Task<bool> HasOpenOrderOnLineAsync(Guid lineId, CancellationToken cancellationToken) =>
        db.ProductionOrders.AnyAsync(
            order => order.CompanyId == db.CurrentCompanyId
                && order.ProductionLineId == lineId
                && (order.Status == OrderStatus.Draft
                    || order.Status == OrderStatus.Released
                    || order.Status == OrderStatus.InProduction),
            cancellationToken);

    public async Task<IReadOnlyList<OrderAmount>> ListAmountsAsync(CancellationToken cancellationToken)
    {
        var orders = await db.ProductionOrders
            .Where(order => order.CompanyId == db.CurrentCompanyId)
            .ToListAsync(cancellationToken);
        return orders
            .Select(order => new OrderAmount(order.Status, order.PlannedQuantity.Value, order.ProducedQuantity.Value))
            .ToList();
    }
}
