using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Basics;

namespace Ordemix.Infrastructure.Persistence.Configurations;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedNever();
        builder.Property(item => item.CompanyId).IsRequired();
        builder.Property(item => item.Code).HasMaxLength(Item.CodeMaxLength).IsRequired();
        builder.Property(item => item.Name).HasMaxLength(Item.NameMaxLength).IsRequired();
        builder.Property(item => item.UnitOfMeasure).HasMaxLength(Item.UnitMaxLength).IsRequired();
        builder.Property(item => item.CodeKey).HasMaxLength(Item.CodeMaxLength).IsRequired();
        builder.Property(item => item.NameSearch).HasMaxLength(Item.NameMaxLength).IsRequired();
        builder.Property(item => item.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(item => item.IsActive).IsRequired();
        builder.HasIndex(item => new { item.CompanyId, item.CodeKey }).IsUnique();
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(item => item.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
