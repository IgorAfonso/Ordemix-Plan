using Ordemix.Application.Common;
using Ordemix.Application.Identity;
using Ordemix.Domain.Basics;

namespace Ordemix.Application.Tests;

public class AuthLinkServiceTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
    private static readonly Guid UserId = Guid.Parse("018f0000-0000-7000-8000-000000000011");

    [Fact]
    public async Task SignIn_accepts_a_known_user_and_password()
    {
        var users = new FakeUsers(Account());
        var service = new AuthLinkService(users, new FakePasswords(), new FixedUser(UserId, CompanyId));

        var result = await service.SignInAsync("ana@empresa-a.example", "senha", CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Equal(UserId, result.Value!.UserId);
        Assert.Equal("Ana", result.Value.Name);
        Assert.Equal(CompanyId, result.Value.CompanyId);
    }

    [Theory]
    [InlineData("ana@empresa-a.example", "errada")]
    [InlineData("ninguém@empresa-a.example", "senha")]
    [InlineData("", "senha")]
    [InlineData("ana@empresa-a.example", "")]
    public async Task SignIn_rejects_unknown_credentials_without_saying_which_part_failed(string email, string password)
    {
        var users = new FakeUsers(Account());
        var service = new AuthLinkService(users, new FakePasswords(), new FixedUser(UserId, CompanyId));

        var result = await service.SignInAsync(email, password, CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.Equal(400, result.StatusCode);
        Assert.Equal("E-mail ou senha inválidos.", result.Detail);
    }

    private static UserAccount Account()
    {
        var created = UserAccount.Create(UserId, CompanyId, "Ana", "ana@empresa-a.example", "hash");
        return created.Value!;
    }

    private sealed class FixedUser(Guid userId, Guid companyId) : ICurrentUser
    {
        public Guid UserId { get; } = userId;
        public Guid CompanyId { get; } = companyId;
    }

    private sealed class FakePasswords : IPasswordChecker
    {
        public bool Matches(UserAccount account, string password) => password == "senha";
    }

    private sealed class FakeUsers(UserAccount account) : IUserAccountRepository
    {
        public Task<UserAccount?> FindByEmailForLoginAsync(string email, CancellationToken cancellationToken)
        {
            var key = email.Trim().ToLowerInvariant();
            return Task.FromResult(account.Email == key ? account : null);
        }

        public Task<UserAccount?> FindCurrentAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult(account.Id == userId ? account : null);
    }
}
