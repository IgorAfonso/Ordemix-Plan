using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence;

public static class DevelopmentSeed
{
    public static readonly Guid CompanyAId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
    public static readonly Guid CompanyBId = Guid.Parse("018f0000-0000-7000-8000-000000000002");
    public static readonly Guid UserAId = Guid.Parse("018f0000-0000-7000-8000-000000000011");
    public static readonly Guid UserBId = Guid.Parse("018f0000-0000-7000-8000-000000000012");

    public const string CompanyAName = "Empresa A";
    public const string CompanyBName = "Empresa B";
    public const string UserAName = "Ana";
    public const string UserBName = "Bruno";
    public const string UserAEmail = "ana@empresa-a.example";
    public const string UserBEmail = "bruno@empresa-b.example";
    public const string UserAPassword = "senha-a";
    public const string UserBPassword = "senha-b";

    public static async Task ApplyAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<OrdemixDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
        if (await db.Companies.AnyAsync(cancellationToken))
            return;

        var hasher = new PasswordHasher<UserAccount>();
        db.Add(Require(Company.Create(CompanyAId, CompanyAName)));
        db.Add(Require(Company.Create(CompanyBId, CompanyBName)));
        db.Add(Require(UserAccount.Create(
            UserAId,
            CompanyAId,
            UserAName,
            UserAEmail,
            hasher.HashPassword(null!, UserAPassword))));
        db.Add(Require(UserAccount.Create(
            UserBId,
            CompanyBId,
            UserBName,
            UserBEmail,
            hasher.HashPassword(null!, UserBPassword))));
        await db.SaveChangesAsync(cancellationToken);
    }

    private static T Require<T>(Domain.Common.DomainResult<T> result)
        where T : class =>
        result.Value ?? throw new InvalidOperationException($"Seed data was refused: {result.Refusal}.");
}
