using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Domain.Basics;

namespace Ordemix.Application.Tests;

public class ItemLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
    private static readonly Guid OtherCompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000002");

    [Fact]
    public async Task Create_registers_an_active_item_for_the_current_company()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);

        var result = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal("PA-01", result.Value!.Code);
        Assert.Equal("Mesa", result.Value.Name);
        Assert.Equal("ManufacturedProduct", result.Value.Type);
        Assert.Equal("un", result.Value.UnitOfMeasure);
        Assert.True(result.Value.IsActive);
        Assert.Equal(CompanyId, repository.Items.Single().CompanyId);
    }

    [Fact]
    public async Task Create_rejects_a_repeated_code_in_the_same_company_even_when_inactive()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);
        await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);
        repository.Items.Single().Deactivate();

        var result = await service.CreateAsync(Command("pa-01", "Outra mesa", "Component", "un"), CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Equal("Já existe um item com este código.", result.Detail);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Create_allows_the_same_code_in_another_company()
    {
        var repository = new FakeItems(CompanyId);
        repository.Items.Add(Item.Create(Guid.CreateVersion7(), OtherCompanyId, "PA-01", "Mesa deles", ItemType.Component, "un").Value!);
        var service = Service(repository, CompanyId);

        var result = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(null, "Mesa", "ManufacturedProduct", "un", "Informe o código.")]
    [InlineData("PA-01", null, "ManufacturedProduct", "un", "Informe o nome.")]
    [InlineData("PA-01", "Mesa", null, "un", "Informe o tipo.")]
    [InlineData("PA-01", "Mesa", " ", "un", "Informe o tipo.")]
    [InlineData("PA-01", "Mesa", "Outro", "un", "Informe o tipo.")]
    [InlineData("PA-01", "Mesa", "ManufacturedProduct", null, "Informe a unidade de medida.")]
    public async Task Create_rejects_missing_required_fields(string? code, string? name, string? type, string? unit, string detail)
    {
        var service = Service(new FakeItems(CompanyId), CompanyId);

        var result = await service.CreateAsync(Command(code, name, type, unit), CancellationToken.None);

        Assert.Equal(detail, result.Detail);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task Update_changes_name_and_unit_and_keeps_the_code()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        var result = await service.UpdateAsync(
            created.Value!.Id,
            new UpdateItemCommand("PA-01", "Mesa retangular", "Component", "pc"),
            CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal("PA-01", result.Value!.Code);
        Assert.Equal("Mesa retangular", result.Value.Name);
        Assert.Equal("Component", result.Value.Type);
        Assert.Equal("pc", result.Value.UnitOfMeasure);
    }

    [Fact]
    public async Task Update_rejects_a_different_code()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        var result = await service.UpdateAsync(
            created.Value!.Id,
            new UpdateItemCommand("OUTRO", "Mesa retangular", "ManufacturedProduct", "un"),
            CancellationToken.None);

        Assert.Equal("O código não pode ser alterado.", result.Detail);
        Assert.Equal("PA-01", repository.Items.Single().Code);
    }

    [Fact]
    public async Task Deactivate_keeps_the_item_consultable()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);
        var created = await service.CreateAsync(Command("MP-01", "Chapa", "RawMaterial", "kg"), CancellationToken.None);

        var deactivated = await service.DeactivateAsync(created.Value!.Id, CancellationToken.None);
        var loaded = await service.GetAsync(created.Value.Id, CancellationToken.None);

        Assert.False(deactivated.Value!.IsActive);
        Assert.True(loaded.Succeeded);
        Assert.Equal("MP-01", loaded.Value!.Code);
        Assert.False(loaded.Value.IsActive);
    }

    [Fact]
    public async Task Delete_is_refused_when_a_current_structure_or_open_order_uses_the_item()
    {
        var repository = new FakeItems(CompanyId);
        var usage = new FakeUsage { InUse = true };
        var service = Service(repository, CompanyId, usage);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        var result = await service.DeleteAsync(created.Value!.Id, CancellationToken.None);

        Assert.Equal("O registro está em uso e não pode ser excluído.", result.Detail);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Delete_removes_an_item_that_is_not_in_use()
    {
        var repository = new FakeItems(CompanyId);
        var service = Service(repository, CompanyId);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        var result = await service.DeleteAsync(created.Value!.Id, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Null(result.Value);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Item_from_another_company_is_not_found()
    {
        var repository = new FakeItems(CompanyId);
        var foreign = Item.Create(Guid.CreateVersion7(), OtherCompanyId, "PA-99", "Deles", ItemType.RawMaterial, "kg").Value!;
        repository.Items.Add(foreign);
        var service = Service(repository, CompanyId);

        var get = await service.GetAsync(foreign.Id, CancellationToken.None);
        var update = await service.UpdateAsync(foreign.Id, new UpdateItemCommand(null, "Novo", "Component", "un"), CancellationToken.None);
        var deactivate = await service.DeactivateAsync(foreign.Id, CancellationToken.None);
        var delete = await service.DeleteAsync(foreign.Id, CancellationToken.None);
        var search = await service.SearchAsync("Deles", CancellationToken.None);

        Assert.Equal(404, get.StatusCode);
        Assert.Equal("Registro não encontrado.", get.Detail);
        Assert.Equal(404, update.StatusCode);
        Assert.Equal(404, deactivate.StatusCode);
        Assert.Equal(404, delete.StatusCode);
        Assert.Empty(search.Value!);
        Assert.Equal("Deles", foreign.Name);
    }

    [Fact]
    public async Task Leaving_manufactured_product_asks_the_structure_port_to_remove_the_current_structure()
    {
        var repository = new FakeItems(CompanyId);
        var structures = new FakeStructures();
        var service = Service(repository, CompanyId, structures: structures);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        await service.UpdateAsync(created.Value!.Id, new UpdateItemCommand(null, "Mesa", "Component", "un"), CancellationToken.None);

        Assert.Equal(created.Value.Id, Assert.Single(structures.RemovedParents));
    }

    [Fact]
    public async Task Staying_a_manufactured_product_does_not_remove_the_structure()
    {
        var repository = new FakeItems(CompanyId);
        var structures = new FakeStructures();
        var service = Service(repository, CompanyId, structures: structures);
        var created = await service.CreateAsync(Command("PA-01", "Mesa", "ManufacturedProduct", "un"), CancellationToken.None);

        await service.UpdateAsync(created.Value!.Id, new UpdateItemCommand(null, "Mesa grande", "ManufacturedProduct", "un"), CancellationToken.None);

        Assert.Empty(structures.RemovedParents);
    }

    private static ItemLinkService Service(
        FakeItems repository,
        Guid companyId,
        FakeUsage? usage = null,
        FakeStructures? structures = null) =>
        new(repository, new FixedUser(Guid.CreateVersion7(), companyId), usage ?? new FakeUsage(), structures ?? new FakeStructures());

    private static CreateItemCommand Command(string? code, string? name, string? type, string? unit) =>
        new(code, name, type, unit);

    private sealed class FixedUser(Guid userId, Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = userId;
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class FakeItems(Guid companyId) : IItemRepository
    {
        public List<Item> Items { get; } = [];

        public Task AddAsync(Item item, CancellationToken cancellationToken)
        {
            Items.Add(item);
            return Task.CompletedTask;
        }

        public Task<Item?> FindAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Items.FirstOrDefault(item => item.Id == id));

        public Task<IReadOnlyList<Item>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
        {
            IEnumerable<Item> query = Items;
            if (!string.IsNullOrWhiteSpace(term))
            {
                var codeKey = Item.ToCodeKey(term);
                var nameSearch = Item.ToNameSearch(term);
                query = query.Where(item => item.CodeKey.Contains(codeKey, StringComparison.Ordinal) || item.NameSearch.Contains(nameSearch, StringComparison.Ordinal));
            }

            return Task.FromResult<IReadOnlyList<Item>>(query.Take(limit).ToList());
        }

        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) =>
            Task.FromResult(Items.Any(item => item.CompanyId == companyId && item.CodeKey == codeKey && item.Id != exceptId));

        public Task DeleteAsync(Item item, CancellationToken cancellationToken)
        {
            Items.Remove(item);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeUsage : IItemUsageQuery
    {
        public bool InUse { get; set; }

        public Task<bool> IsReferencedByCurrentStructureOrOpenOrderAsync(Guid itemId, CancellationToken cancellationToken) =>
            Task.FromResult(InUse);
    }

    private sealed class FakeStructures : IManufacturedStructurePort
    {
        public List<Guid> RemovedParents { get; } = [];

        public Task RemoveCurrentStructureAsync(Guid parentItemId, CancellationToken cancellationToken)
        {
            RemovedParents.Add(parentItemId);
            return Task.CompletedTask;
        }
    }
}
