using Microsoft.EntityFrameworkCore;
using Ordemix.Application.Common;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductEngineering;
using Ordemix.Domain.ProductionOrders;
using Ordemix.Infrastructure.Persistence.Configurations;

namespace Ordemix.Infrastructure.Persistence;

public sealed class OrdemixDbContext : DbContext
{
    public OrdemixDbContext(DbContextOptions<OrdemixDbContext> options, ICurrentUser currentUser)
        : base(options)
    {
        CurrentCompanyId = currentUser.CompanyId;
    }

    public Guid CurrentCompanyId { get; }

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<UserAccount> Users => Set<UserAccount>();

    public DbSet<Item> Items => Set<Item>();

    public DbSet<ProductionLine> ProductionLines => Set<ProductionLine>();

    public DbSet<ProductionResource> ProductionResources => Set<ProductionResource>();

    public DbSet<CompanyCounter> CompanyCounters => Set<CompanyCounter>();

    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();

    public DbSet<FrozenComponent> FrozenComponents => Set<FrozenComponent>();

    public DbSet<StructureLine> StructureLines => Set<StructureLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        modelBuilder.ApplyConfiguration(new UserAccountConfiguration());
        modelBuilder.ApplyConfiguration(new ItemConfiguration());
        modelBuilder.ApplyConfiguration(new ProductionLineConfiguration());
        modelBuilder.ApplyConfiguration(new ProductionResourceConfiguration());
        modelBuilder.ApplyConfiguration(new CompanyCounterConfiguration());
        modelBuilder.ApplyConfiguration(new ProductionOrderConfiguration());
        modelBuilder.ApplyConfiguration(new FrozenComponentConfiguration());
        modelBuilder.ApplyConfiguration(new StructureLineConfiguration());
        modelBuilder.Entity<UserAccount>().HasQueryFilter(user => user.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<Item>().HasQueryFilter(item => item.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<ProductionLine>().HasQueryFilter(line => line.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<ProductionResource>().HasQueryFilter(resource => resource.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<CompanyCounter>().HasQueryFilter(counter => counter.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<ProductionOrder>().HasQueryFilter(order => order.CompanyId == CurrentCompanyId);
        modelBuilder.Entity<StructureLine>().HasQueryFilter(line => line.CompanyId == CurrentCompanyId);
    }
}
