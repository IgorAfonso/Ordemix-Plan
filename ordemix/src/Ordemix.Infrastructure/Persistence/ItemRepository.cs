using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Basics;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class ItemRepository(OrdemixDbContext db) : IItemRepository
{
    public Task AddAsync(Item item, CancellationToken cancellationToken)
    {
        db.Items.Add(item);
        return Task.CompletedTask;
    }

    public Task<Item?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.Items.FirstOrDefaultAsync(
            item => item.Id == id && item.CompanyId == db.CurrentCompanyId,
            cancellationToken);

    public async Task<IReadOnlyList<Item>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
    {
        var query = db.Items.Where(item => item.CompanyId == db.CurrentCompanyId);
        if (!string.IsNullOrWhiteSpace(term))
        {
            var codeKey = Item.ToCodeKey(term);
            var nameSearch = Item.ToNameSearch(term);
            query = query.Where(item => item.CodeKey.Contains(codeKey) || item.NameSearch.Contains(nameSearch));
        }

        return await query
            .OrderByDescending(item => item.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> CodeExistsAsync(string codeKey, Guid? exceptId, CancellationToken cancellationToken) =>
        db.Items.AnyAsync(
            item => item.CompanyId == db.CurrentCompanyId
                && item.CodeKey == codeKey
                && (exceptId == null || item.Id != exceptId),
            cancellationToken);

    public Task DeleteAsync(Item item, CancellationToken cancellationToken)
    {
        db.Items.Remove(item);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        db.SaveChangesAsync(cancellationToken);
}
