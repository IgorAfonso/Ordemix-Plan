using Ordemix.Application.Common;
using Ordemix.Domain.Common;

namespace Ordemix.Application.Identity;

public sealed class AuthLinkService(IUserAccountRepository users, IPasswordChecker passwords, ICurrentUser currentUser)
{
    public async Task<OperationResult<SessionModel>> SignInAsync(
        string? email,
        string? password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Refuse(DomainRefusal.InvalidCredentials);

        var account = await users.FindByEmailForLoginAsync(email, cancellationToken);
        if (account is null || !passwords.Matches(account, password))
            return Refuse(DomainRefusal.InvalidCredentials);

        return OperationResult<SessionModel>.Success(
            new SessionModel(account.Id, account.Name, account.CompanyId),
            "Sessão iniciada.");
    }

    public OperationResult<object?> SignOut() =>
        OperationResult<object?>.Success(null, "Sessão encerrada.");

    public async Task<OperationResult<SessionModel>> MeAsync(CancellationToken cancellationToken)
    {
        var account = await users.FindCurrentAsync(currentUser.UserId, cancellationToken);
        if (account is null || account.CompanyId != currentUser.CompanyId)
            return Refuse(DomainRefusal.NotFound);

        return OperationResult<SessionModel>.Success(
            new SessionModel(account.Id, account.Name, account.CompanyId),
            "Sessão consultada.");
    }

    private static OperationResult<SessionModel> Refuse(DomainRefusal refusal) =>
        OperationResult<SessionModel>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));
}
