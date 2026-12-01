using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductEngineering;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class StructureLineConfiguration : IEntityTypeConfiguration<StructureLine>
{
    public void Configure(EntityTypeBuilder<StructureLine> builder)
    {
        builder.ToTable("StructureLines");
        builder.HasKey(line => line.Id);
        builder.Property(line => line.Id).ValueGeneratedNever();
        builder.Property(line => line.Quantity).AsQuantity();
        builder.HasIndex(line => new { line.ParentItemId, line.ComponentItemId }).IsUnique();
        builder.HasOne<Company>().WithMany().HasForeignKey(line => line.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Item>().WithMany().HasForeignKey(line => line.ParentItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Item>().WithMany().HasForeignKey(line => line.ComponentItemId).OnDelete(DeleteBehavior.Restrict);
    }
}
