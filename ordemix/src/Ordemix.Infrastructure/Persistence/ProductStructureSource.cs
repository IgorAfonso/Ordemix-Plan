using Microsoft.EntityFrameworkCore;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ProductStructureSource(OrdemixDbContext db) : IProductStructureSource
{
    public async Task<IReadOnlyList<StructureComponentNode>> ReadChildrenAsync(Guid parentItemId, CancellationToken cancellationToken)
    {
        var lines = await db.StructureLines.Where(line => line.CompanyId == db.CurrentCompanyId).ToListAsync(cancellationToken);
        var items = await db.Items.Where(item => item.CompanyId == db.CurrentCompanyId).ToDictionaryAsync(item => item.Id, cancellationToken);
        return Build(parentItemId, lines, items, new HashSet<Guid>());
    }

    private static IReadOnlyList<StructureComponentNode> Build(
        Guid parentId,
        IReadOnlyList<Domain.ProductEngineering.StructureLine> lines,
        IReadOnlyDictionary<Guid, Item> items,
        HashSet<Guid> ancestors)
    {
        ancestors.Add(parentId);
        var children = new List<StructureComponentNode>();
        foreach (var line in lines.Where(line => line.ParentItemId == parentId))
        {
            if (!items.TryGetValue(line.ComponentItemId, out var item) || ancestors.Contains(item.Id))
                continue;

            children.Add(new StructureComponentNode(
                item.Id,
                item.Code,
                item.Name,
                item.Type,
                item.UnitOfMeasure,
                line.Quantity.Value,
                Build(item.Id, lines, items, ancestors)));
        }

        ancestors.Remove(parentId);
        return children;
    }
}
