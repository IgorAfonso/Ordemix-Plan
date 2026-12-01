using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductionOrders;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class ProductionOrderConfiguration : IEntityTypeConfiguration<ProductionOrder>
{
    public void Configure(EntityTypeBuilder<ProductionOrder> builder)
    {
        builder.ToTable("ProductionOrders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();
        builder.Property(order => order.Code).HasMaxLength(20).IsRequired();
        builder.Property(order => order.ProductCode).HasMaxLength(Item.CodeMaxLength).IsRequired();
        builder.Property(order => order.ProductName).HasMaxLength(Item.NameMaxLength).IsRequired();
        builder.Property(order => order.ProductUnit).HasMaxLength(Item.UnitMaxLength).IsRequired();
        builder.Property(order => order.ProductType).HasConversion<string>().HasMaxLength(32);
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(order => order.LineCode).HasMaxLength(ProductionLine.CodeMaxLength);
        builder.Property(order => order.LineName).HasMaxLength(ProductionLine.NameMaxLength);
        builder.Property(order => order.PlannedQuantity).AsQuantity();
        builder.Property(order => order.ProducedQuantity).AsConcurrencyQuantity();
        builder.HasIndex(order => new { order.CompanyId, order.Code }).IsUnique();
        builder.HasOne<Company>().WithMany().HasForeignKey(order => order.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
