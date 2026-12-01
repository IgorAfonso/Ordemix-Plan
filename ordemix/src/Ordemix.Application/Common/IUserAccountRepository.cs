using Ordemix.Domain.Basics;

namespace Ordemix.Application.Common;

public interface IUserAccountRepository
{
    Task<UserAccount?> FindByEmailForLoginAsync(string email, CancellationToken cancellationToken);

    Task<UserAccount?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken);
}
