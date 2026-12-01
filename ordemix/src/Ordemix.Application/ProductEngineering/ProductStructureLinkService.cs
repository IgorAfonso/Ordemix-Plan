using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;
using Ordemix.Domain.ProductEngineering;

namespace Ordemix.Application.ProductEngineering;

public sealed class ProductStructureLinkService(
    IStructureLineRepository lines,
    IItemRepository items,
    ICurrentUser currentUser)
{
    public async Task<OperationResult<StructureNodeModel>> GetAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var parent = await FindOwnedAsync(itemId, cancellationToken);
        if (parent is null)
            return Refuse<StructureNodeModel>(DomainRefusal.NotFound);
        if (parent.Type != ItemType.ManufacturedProduct)
            return Refuse<StructureNodeModel>(DomainRefusal.StructureNotManufactured);

        return OperationResult<StructureNodeModel>.Success(await BuildRootAsync(parent, cancellationToken), "Estrutura consultada.");
    }

    public async Task<OperationResult<StructureNodeModel>> AddAsync(
        Guid itemId,
        Guid componentItemId,
        decimal quantity,
        CancellationToken cancellationToken)
    {
        var parent = await UsableParentAsync(itemId, cancellationToken);
        if (parent.Refusal is DomainRefusal parentRefusal)
            return Refuse<StructureNodeModel>(parentRefusal);

        var component = await UsableComponentAsync(componentItemId, cancellationToken);
        if (component.Refusal is DomainRefusal componentRefusal)
            return Refuse<StructureNodeModel>(componentRefusal);

        var existing = await lines.ListAsync(cancellationToken);
        if (StructureGraph.CanAdd(
                existing.Select(line => new StructureGraph.Edge(line.ParentItemId, line.ComponentItemId)),
                parent.Item!.Id,
                component.Item!.Id) is DomainRefusal graphRefusal)
            return Refuse<StructureNodeModel>(graphRefusal);

        var created = StructureLine.Create(Guid.CreateVersion7(), currentUser.CompanyId, parent.Item.Id, component.Item.Id, quantity);
        if (!created.Succeeded)
            return Refuse<StructureNodeModel>(created.Refusal!.Value);

        await lines.AddAsync(created.Value!, cancellationToken);
        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<StructureNodeModel>.Success(await BuildRootAsync(parent.Item, cancellationToken), "Componente incluído.");
    }

    public async Task<OperationResult<StructureNodeModel>> ChangeQuantityAsync(
        Guid itemId,
        Guid componentItemId,
        decimal quantity,
        CancellationToken cancellationToken)
    {
        var parent = await FindOwnedAsync(itemId, cancellationToken);
        if (parent is null)
            return Refuse<StructureNodeModel>(DomainRefusal.NotFound);

        var line = await lines.FindAsync(parent.Id, componentItemId, cancellationToken);
        if (line is null || line.CompanyId != currentUser.CompanyId)
            return Refuse<StructureNodeModel>(DomainRefusal.NotFound);
        if (line.ChangeQuantity(quantity) is DomainRefusal refusal)
            return Refuse<StructureNodeModel>(refusal);

        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<StructureNodeModel>.Success(await BuildRootAsync(parent, cancellationToken), "Quantidade atualizada.");
    }

    public async Task<OperationResult<StructureNodeModel?>> RemoveAsync(
        Guid itemId,
        Guid componentItemId,
        CancellationToken cancellationToken)
    {
        var parent = await FindOwnedAsync(itemId, cancellationToken);
        if (parent is null)
            return Refuse<StructureNodeModel?>(DomainRefusal.NotFound);

        var line = await lines.FindAsync(parent.Id, componentItemId, cancellationToken);
        if (line is null || line.CompanyId != currentUser.CompanyId)
            return Refuse<StructureNodeModel?>(DomainRefusal.NotFound);

        await lines.DeleteAsync(line, cancellationToken);
        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<StructureNodeModel?>.Success(null, "Componente removido.");
    }

    private async Task<(Item? Item, DomainRefusal? Refusal)> UsableParentAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var parent = await FindOwnedAsync(itemId, cancellationToken);
        if (parent is null)
            return (null, DomainRefusal.NotFound);
        if (parent.Type != ItemType.ManufacturedProduct)
            return (null, DomainRefusal.StructureNotManufactured);
        if (!parent.IsActive)
            return (null, DomainRefusal.InactiveRecord);

        return (parent, null);
    }

    private async Task<(Item? Item, DomainRefusal? Refusal)> UsableComponentAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var component = await FindOwnedAsync(itemId, cancellationToken);
        if (component is null)
            return (null, DomainRefusal.NotFound);
        if (!component.IsActive)
            return (null, DomainRefusal.InactiveRecord);

        return (component, null);
    }

    private async Task<Item?> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.FindAsync(id, cancellationToken);
        return item is null || item.CompanyId != currentUser.CompanyId ? null : item;
    }

    private async Task<StructureNodeModel> BuildRootAsync(Item parent, CancellationToken cancellationToken)
    {
        var all = await lines.ListAsync(cancellationToken);
        var components = await BuildChildrenAsync(parent.Id, all, new HashSet<Guid>(), cancellationToken);
        return new StructureNodeModel(parent.Code, parent.Name, parent.Type.ToString(), parent.UnitOfMeasure, 1m, components);
    }

    private async Task<IReadOnlyList<StructureNodeModel>> BuildChildrenAsync(
        Guid parentId,
        IReadOnlyList<StructureLine> all,
        HashSet<Guid> ancestors,
        CancellationToken cancellationToken)
    {
        ancestors.Add(parentId);
        var nodes = new List<StructureNodeModel>();
        foreach (var line in all.Where(line => line.ParentItemId == parentId && line.CompanyId == currentUser.CompanyId))
        {
            var component = await FindOwnedAsync(line.ComponentItemId, cancellationToken);
            if (component is null)
                continue;

            var children = ancestors.Contains(component.Id)
                ? []
                : await BuildChildrenAsync(component.Id, all, ancestors, cancellationToken);
            nodes.Add(new StructureNodeModel(
                component.Code,
                component.Name,
                component.Type.ToString(),
                component.UnitOfMeasure,
                line.Quantity.Value,
                children));
        }

        ancestors.Remove(parentId);
        return nodes;
    }

    private static OperationResult<T> Refuse<T>(DomainRefusal refusal) =>
        OperationResult<T>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));
}
