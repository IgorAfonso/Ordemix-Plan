using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Basics;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ItemUsageQuery(OrdemixDbContext db) : IItemUsageQuery
{
    public async Task<bool> IsReferencedByCurrentStructureOrOpenOrderAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var inStructure = await db.StructureLines.AnyAsync(
            line => line.CompanyId == db.CurrentCompanyId
                && (line.ParentItemId == itemId || line.ComponentItemId == itemId),
            cancellationToken);
        if (inStructure)
            return true;

        return await db.ProductionOrders.AnyAsync(
            order => order.CompanyId == db.CurrentCompanyId
                && order.ItemId == itemId
                && order.Status != OrderStatus.Completed
                && order.Status != OrderStatus.Cancelled,
            cancellationToken);
    }
}
