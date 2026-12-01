using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class ProductionResourceConfiguration : IEntityTypeConfiguration<ProductionResource>
{
    public void Configure(EntityTypeBuilder<ProductionResource> builder)
    {
        builder.ToTable("ProductionResources");
        builder.HasKey(resource => resource.Id);
        builder.Property(resource => resource.Id).ValueGeneratedNever();
        builder.Property(resource => resource.Code).HasMaxLength(ProductionResource.CodeMaxLength).IsRequired();
        builder.Property(resource => resource.Name).HasMaxLength(ProductionResource.NameMaxLength).IsRequired();
        builder.Property(resource => resource.CodeKey).HasMaxLength(ProductionResource.CodeMaxLength).IsRequired();
        builder.Property(resource => resource.NameSearch).HasMaxLength(ProductionResource.NameMaxLength).IsRequired();
        builder.HasIndex(resource => new { resource.CompanyId, resource.CodeKey }).IsUnique();
        builder.HasOne<Company>().WithMany().HasForeignKey(resource => resource.CompanyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductionLine>().WithMany().HasForeignKey(resource => resource.ProductionLineId).OnDelete(DeleteBehavior.Restrict);
    }
}
