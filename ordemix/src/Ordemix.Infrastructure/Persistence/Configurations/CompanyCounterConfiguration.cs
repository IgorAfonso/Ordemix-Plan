using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class CompanyCounterConfiguration : IEntityTypeConfiguration<CompanyCounter>
{
    public void Configure(EntityTypeBuilder<CompanyCounter> builder)
    {
        builder.ToTable("CompanyCounters");
        builder.HasKey(counter => new { counter.CompanyId, counter.Series });
        builder.Property(counter => counter.Series).HasMaxLength(40);
        builder.Property(counter => counter.NextNumber).IsConcurrencyToken();
        builder.HasOne<Domain.Basics.Company>().WithMany().HasForeignKey(counter => counter.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
