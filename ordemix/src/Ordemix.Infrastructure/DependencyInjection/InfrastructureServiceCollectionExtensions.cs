using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ordemix.Application.Basics;
using Ordemix.Application.Common;
using Ordemix.Application.Identity;
using Ordemix.Application.ProductEngineering;
using Ordemix.Application.ProductionOrders;
using Ordemix.Infrastructure.Identity;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public const string SqliteProvider = "Sqlite";

    public static IServiceCollection AddOrdemixInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"];
        if (!string.Equals(provider, SqliteProvider, StringComparison.Ordinal))
            throw new InvalidOperationException($"Database provider '{provider}' is not registered.");

        var connectionString = configuration["Database:ConnectionString"];
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database:ConnectionString is required.");

        services.AddDbContext<OrdemixDbContext>(options => options.UseSqlite(connectionString));
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddScoped<IUserAccountRepository, UserAccountRepository>();
        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IItemUsageQuery, ItemUsageQuery>();
        services.AddScoped<IProductionLineRepository, ProductionLineRepository>();
        services.AddScoped<IProductionResourceRepository, ProductionResourceRepository>();
        services.AddScoped<IProductionOrderRepository, ProductionOrderRepository>();
        services.AddScoped<IStructureLineRepository, StructureLineRepository>();
        services.AddScoped<IManufacturedStructurePort, StructureLineRepository>();
        services.AddScoped<IProductStructureSource, ProductStructureSource>();
        services.AddSingleton<IPasswordChecker, IdentityPasswordChecker>();

        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/sign-in";
                options.Cookie.Name = "ordemix.auth";
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
