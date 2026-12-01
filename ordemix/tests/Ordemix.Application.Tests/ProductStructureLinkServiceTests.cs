using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Application.ProductEngineering;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductEngineering;

namespace Ordemix.Application.Tests;

public class ProductStructureLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");

    [Fact]
    public async Task Add_change_remove_and_tree_query_follow_the_direct_edge()
    {
        var parent = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var child = Item.Create(Guid.CreateVersion7(), CompanyId, "SC-01", "Tampo", ItemType.ManufacturedProduct, "un").Value!;
        var grandchild = Item.Create(Guid.CreateVersion7(), CompanyId, "CP-01", "Parafuso", ItemType.Component, "un").Value!;
        var service = Service(parent, child, grandchild);

        var added = await service.AddAsync(parent.Id, child.Id, 2m, CancellationToken.None);
        await service.AddAsync(child.Id, grandchild.Id, 8m, CancellationToken.None);
        var changed = await service.ChangeQuantityAsync(parent.Id, child.Id, 3m, CancellationToken.None);
        var tree = await service.GetAsync(parent.Id, CancellationToken.None);
        var removed = await service.RemoveAsync(parent.Id, child.Id, CancellationToken.None);
        var after = await service.GetAsync(parent.Id, CancellationToken.None);
        var childTree = await service.GetAsync(child.Id, CancellationToken.None);

        Assert.Equal("Componente incluído.", added.Message);
        Assert.Equal(3m, changed.Value!.Components.Single().Quantity);
        Assert.Equal("SC-01", tree.Value!.Components.Single().Code);
        Assert.Equal("CP-01", tree.Value.Components.Single().Components.Single().Code);
        Assert.True(removed.Succeeded);
        Assert.Null(removed.Value);
        Assert.Empty(after.Value!.Components);
        Assert.Equal("CP-01", childTree.Value!.Components.Single().Code);
    }

    [Fact]
    public async Task Non_manufactured_parent_inactive_item_and_extra_decimals_are_refused()
    {
        var component = Item.Create(Guid.CreateVersion7(), CompanyId, "CP-01", "Parafuso", ItemType.Component, "un").Value!;
        var inactive = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-02", "Cadeira", ItemType.ManufacturedProduct, "un").Value!;
        inactive.Deactivate();
        var parent = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un").Value!;
        var service = Service(component, inactive, parent);

        var parentType = await service.GetAsync(component.Id, CancellationToken.None);
        var inactiveComponent = await service.AddAsync(parent.Id, inactive.Id, 1m, CancellationToken.None);
        var scale = await service.AddAsync(parent.Id, component.Id, 1.2345m, CancellationToken.None);

        Assert.Equal("Só produto fabricado possui estrutura.", parentType.Detail);
        Assert.Equal("O registro está inativo.", inactiveComponent.Detail);
        Assert.Equal("A quantidade aceita no máximo 3 casas decimais.", scale.Detail);
        Assert.Equal(1.2345m, 1.2345m);
    }

    private static ProductStructureLinkService Service(params Item[] items)
    {
        var repository = new ItemRepository(items);
        return new ProductStructureLinkService(new StructureRepository(), repository, new FixedUser(CompanyId));
    }

    private sealed class FixedUser(Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = Guid.CreateVersion7();
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class ItemRepository(IEnumerable<Item> items) : IItemRepository
    {
        public List<Item> Items { get; } = items.ToList();
        public Task AddAsync(Item item, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<Item?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Items.FirstOrDefault(item => item.Id == id));
        public Task<IReadOnlyList<Item>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Item>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(Item item, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class StructureRepository : IStructureLineRepository
    {
        public List<StructureLine> Lines { get; } = [];
        public Task AddAsync(StructureLine line, CancellationToken cancellationToken)
        {
            Lines.Add(line);
            return Task.CompletedTask;
        }
        public Task<StructureLine?> FindAsync(Guid parentItemId, Guid componentItemId, CancellationToken cancellationToken) =>
            Task.FromResult(Lines.FirstOrDefault(line => line.ParentItemId == parentItemId && line.ComponentItemId == componentItemId));
        public Task<IReadOnlyList<StructureLine>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<StructureLine>>(Lines.ToList());
        public Task DeleteAsync(StructureLine line, CancellationToken cancellationToken)
        {
            Lines.Remove(line);
            return Task.CompletedTask;
        }
        public Task DeleteForParentAsync(Guid parentItemId, CancellationToken cancellationToken)
        {
            Lines.RemoveAll(line => line.ParentItemId == parentItemId);
            return Task.CompletedTask;
        }
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
