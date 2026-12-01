using Microsoft.AspNetCore.Identity;
using Ordemix.Application.Identity;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Identity;

public sealed class IdentityPasswordChecker : IPasswordChecker
{
    private readonly PasswordHasher<UserAccount> _hasher = new();

    public bool Matches(UserAccount account, string password)
    {
        var result = _hasher.VerifyHashedPassword(account, account.PasswordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
