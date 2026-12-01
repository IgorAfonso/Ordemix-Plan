using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Domain.Basics;

namespace Ordemix.Application.Tests;

public class ProductionResourceLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");

    [Fact]
    public async Task Resource_is_created_on_an_active_line_and_refused_on_an_inactive_one()
    {
        var active = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var inactive = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-02", "Pintura").Value!;
        inactive.Deactivate();
        var resources = new ResourceRepository();
        var service = new ProductionResourceLinkService(resources, new LineRepository(active, inactive), new FixedUser(CompanyId));

        var created = await service.CreateAsync(new CreateProductionResourceCommand(active.Id, "MQ-01", "Serra"), CancellationToken.None);
        var refused = await service.CreateAsync(new CreateProductionResourceCommand(inactive.Id, "MQ-02", "Cabine"), CancellationToken.None);

        Assert.True(created.Succeeded);
        Assert.Equal(active.Id, created.Value!.ProductionLineId);
        Assert.Equal("O recurso só pode ser vinculado a uma linha ativa.", refused.Detail);
    }

    [Fact]
    public async Task Code_is_unique_in_the_company_and_deactivation_does_not_consult_orders()
    {
        var line = ProductionLine.Create(Guid.CreateVersion7(), CompanyId, "LN-01", "Montagem").Value!;
        var resources = new ResourceRepository();
        var service = new ProductionResourceLinkService(resources, new LineRepository(line), new FixedUser(CompanyId));
        var created = await service.CreateAsync(new CreateProductionResourceCommand(line.Id, "MQ-01", "Serra"), CancellationToken.None);

        var duplicate = await service.CreateAsync(new CreateProductionResourceCommand(line.Id, "mq-01", "Outra"), CancellationToken.None);
        var deactivated = await service.DeactivateAsync(created.Value!.Id, CancellationToken.None);

        Assert.Equal("Já existe um recurso com este código.", duplicate.Detail);
        Assert.True(deactivated.Succeeded);
        Assert.False(deactivated.Value!.IsActive);
    }

    private sealed class FixedUser(Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = Guid.CreateVersion7();
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class LineRepository(params ProductionLine[] lines) : IProductionLineRepository
    {
        public Task AddAsync(ProductionLine line, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<ProductionLine?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(lines.FirstOrDefault(line => line.Id == id));
        public Task<IReadOnlyList<ProductionLine>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionLine>>([]);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(ProductionLine line, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class ResourceRepository : IProductionResourceRepository
    {
        public List<ProductionResource> Resources { get; } = [];
        public Task AddAsync(ProductionResource resource, CancellationToken cancellationToken)
        {
            Resources.Add(resource);
            return Task.CompletedTask;
        }
        public Task<ProductionResource?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Resources.FirstOrDefault(resource => resource.Id == id));
        public Task<IReadOnlyList<ProductionResource>> SearchAsync(string? term, int limit, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ProductionResource>>(Resources);
        public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) =>
            Task.FromResult(Resources.Any(resource => resource.CompanyId == CompanyId && resource.CodeKey == codeKey && resource.Id != exceptId));
        public Task<bool> AnyOnLineAsync(Guid lineId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task DeleteAsync(ProductionResource resource, CancellationToken cancellationToken)
        {
            Resources.Remove(resource);
            return Task.CompletedTask;
        }
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
