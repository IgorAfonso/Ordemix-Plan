using Ordemix.Domain.Basics;

namespace Ordemix.Application.Identity;

public interface IPasswordChecker
{
    bool Matches(UserAccount account, string password);
}
