using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class ProductionLineConfiguration : IEntityTypeConfiguration<ProductionLine>
{
    public void Configure(EntityTypeBuilder<ProductionLine> builder)
    {
        builder.ToTable("ProductionLines");
        builder.HasKey(line => line.Id);
        builder.Property(line => line.Id).ValueGeneratedNever();
        builder.Property(line => line.Code).HasMaxLength(ProductionLine.CodeMaxLength).IsRequired();
        builder.Property(line => line.Name).HasMaxLength(ProductionLine.NameMaxLength).IsRequired();
        builder.Property(line => line.CodeKey).HasMaxLength(ProductionLine.CodeMaxLength).IsRequired();
        builder.Property(line => line.NameSearch).HasMaxLength(ProductionLine.NameMaxLength).IsRequired();
        builder.HasIndex(line => new { line.CompanyId, line.CodeKey }).IsUnique();
        builder.HasOne<Company>().WithMany().HasForeignKey(line => line.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
