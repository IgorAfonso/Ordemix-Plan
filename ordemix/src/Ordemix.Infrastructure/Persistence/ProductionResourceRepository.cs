using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Basics;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ProductionResourceRepository(OrdemixDbContext db) : IProductionResourceRepository
{
    public Task AddAsync(ProductionResource resource, CancellationToken cancellationToken)
    {
        db.ProductionResources.Add(resource);
        return Task.CompletedTask;
    }

    public Task<ProductionResource?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.ProductionResources.FirstOrDefaultAsync(
            resource => resource.Id == id && resource.CompanyId == db.CurrentCompanyId,
            cancellationToken);

    public async Task<IReadOnlyList<ProductionResource>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
    {
        var query = db.ProductionResources.Where(resource => resource.CompanyId == db.CurrentCompanyId);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var codeKey = ProductionResource.ToCodeKey(term);
            var nameSearch = term.Trim().ToLowerInvariant();
            query = query.Where(resource => resource.CodeKey.Contains(codeKey) || resource.NameSearch.Contains(nameSearch));
        }

        return await query.OrderByDescending(resource => resource.Id).Take(limit).ToListAsync(cancellationToken);
    }

    public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) =>
        db.ProductionResources.AnyAsync(
            resource => resource.CompanyId == db.CurrentCompanyId
                && resource.CodeKey == codeKey
                && (exceptId == null || resource.Id != exceptId),
            cancellationToken);

    public Task<bool> AnyOnLineAsync(Guid lineId, CancellationToken cancellationToken) =>
        db.ProductionResources.AnyAsync(
            resource => resource.CompanyId == db.CurrentCompanyId && resource.ProductionLineId == lineId,
            cancellationToken);

    public Task DeleteAsync(ProductionResource resource, CancellationToken cancellationToken)
    {
        db.ProductionResources.Remove(resource);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
