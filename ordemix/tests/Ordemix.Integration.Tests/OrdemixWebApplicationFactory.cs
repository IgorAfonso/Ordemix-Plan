using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

public sealed class OrdemixWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"ordemix-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Development);
        builder.ConfigureServices(services =>
        {
            var registrations = services.Where(service =>
                service.ServiceType == typeof(OrdemixDbContext) ||
                service.ServiceType == typeof(DbContextOptions<OrdemixDbContext>) ||
                service.ServiceType == typeof(IDbContextOptionsConfiguration<OrdemixDbContext>)).ToList();
            foreach (var registration in registrations)
                services.Remove(registration);

            services.AddDbContext<OrdemixDbContext>(options => options.UseSqlite($"Data Source={_databasePath}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        Delete(_databasePath);
        Delete(_databasePath + "-wal");
        Delete(_databasePath + "-shm");
    }

    private static void Delete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (IOException)
        {
        }
    }
}
