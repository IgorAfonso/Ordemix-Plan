using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductionOrders;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class FrozenComponentConfiguration : IEntityTypeConfiguration<FrozenComponent>
{
    public void Configure(EntityTypeBuilder<FrozenComponent> builder)
    {
        builder.ToTable("FrozenComponents");
        builder.HasKey(component => component.Id);
        builder.Property(component => component.Id).ValueGeneratedNever();
        builder.Property(component => component.Code).HasMaxLength(Item.CodeMaxLength).IsRequired();
        builder.Property(component => component.Name).HasMaxLength(Item.NameMaxLength).IsRequired();
        builder.Property(component => component.UnitOfMeasure).HasMaxLength(Item.UnitMaxLength).IsRequired();
        builder.Property(component => component.Type).HasConversion<string>().HasMaxLength(32);
        builder.Property(component => component.Quantity).AsQuantity();
        builder.HasOne<ProductionOrder>().WithMany().HasForeignKey(component => component.ProductionOrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(component => component.ProductionOrderId);
    }
}
