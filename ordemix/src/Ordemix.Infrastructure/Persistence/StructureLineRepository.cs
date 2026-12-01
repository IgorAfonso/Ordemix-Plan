using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Basics;
using Ordemix.Application.ProductEngineering;
using Ordemix.Domain.ProductEngineering;

namespace Ordemix.Infrastructure.Persistence;

public sealed class StructureLineRepository(OrdemixDbContext db) : IStructureLineRepository, IManufacturedStructurePort
{
    public Task AddAsync(StructureLine line, CancellationToken cancellationToken)
    {
        db.StructureLines.Add(line);
        return Task.CompletedTask;
    }

    public Task<StructureLine?> FindAsync(Guid parentItemId, Guid componentItemId, CancellationToken cancellationToken) =>
        db.StructureLines.FirstOrDefaultAsync(
            line => line.CompanyId == db.CurrentCompanyId
                && line.ParentItemId == parentItemId
                && line.ComponentItemId == componentItemId,
            cancellationToken);

    public async Task<IReadOnlyList<StructureLine>> ListAsync(CancellationToken cancellationToken) =>
        await db.StructureLines.Where(line => line.CompanyId == db.CurrentCompanyId).ToListAsync(cancellationToken);

    public Task DeleteAsync(StructureLine line, CancellationToken cancellationToken)
    {
        db.StructureLines.Remove(line);
        return Task.CompletedTask;
    }

    public async Task DeleteForParentAsync(Guid parentItemId, CancellationToken cancellationToken)
    {
        var lines = await db.StructureLines
            .Where(line => line.CompanyId == db.CurrentCompanyId && line.ParentItemId == parentItemId)
            .ToListAsync(cancellationToken);
        db.StructureLines.RemoveRange(lines);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    public async Task RemoveCurrentStructureAsync(Guid parentItemId, CancellationToken cancellationToken)
    {
        await DeleteForParentAsync(parentItemId, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
