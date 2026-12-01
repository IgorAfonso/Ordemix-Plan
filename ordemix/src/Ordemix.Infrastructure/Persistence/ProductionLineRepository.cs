using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Basics;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ProductionLineRepository(OrdemixDbContext db) : IProductionLineRepository
{
    public Task AddAsync(ProductionLine line, CancellationToken cancellationToken)
    {
        db.ProductionLines.Add(line);
        return Task.CompletedTask;
    }

    public Task<ProductionLine?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.ProductionLines.FirstOrDefaultAsync(
            line => line.Id == id && line.CompanyId == db.CurrentCompanyId,
            cancellationToken);

    public async Task<IReadOnlyList<ProductionLine>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
    {
        var query = db.ProductionLines.Where(line => line.CompanyId == db.CurrentCompanyId);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var codeKey = ProductionLine.ToCodeKey(term);
            var nameSearch = ProductionLine.ToNameSearch(term);
            query = query.Where(line => line.CodeKey.Contains(codeKey) || line.NameSearch.Contains(nameSearch));
        }

        return await query.OrderByDescending(line => line.Id).Take(limit).ToListAsync(cancellationToken);
    }

    public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) =>
        db.ProductionLines.AnyAsync(
            line => line.CompanyId == db.CurrentCompanyId && line.CodeKey == codeKey && (exceptId == null || line.Id != exceptId),
            cancellationToken);

    public Task DeleteAsync(ProductionLine line, CancellationToken cancellationToken)
    {
        db.ProductionLines.Remove(line);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}
