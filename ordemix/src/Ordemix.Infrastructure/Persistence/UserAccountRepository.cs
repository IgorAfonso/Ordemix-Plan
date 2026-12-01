using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Common;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public sealed class UserAccountRepository(OrdemixDbContext db) : IUserAccountRepository
{
    public Task<UserAccount?> FindByEmailForLoginAsync(string email, CancellationToken cancellationToken)
    {
        var key = email.Trim().ToLowerInvariant();
        return db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(user => user.Email == key, cancellationToken);
    }

    public Task<UserAccount?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Users.FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);
}
