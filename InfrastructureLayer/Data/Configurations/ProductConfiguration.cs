using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfrastructureLayer.Data.Configurations;

/// <summary>Fluent configuration for the <see cref="Product"/> aggregate.</summary>
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(Product.MaxNameLength);

        builder.Property(p => p.Description)
            .HasMaxLength(Product.MaxDescriptionLength);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Stock)
            .IsRequired();

        // Deterministic seed data so a fresh database is never empty.
        builder.HasData(
            Product.Rehydrate(1, "Laptop", "High-end gaming laptop", 1500.00m, 10),
            Product.Rehydrate(2, "Smartphone", "Latest model smartphone", 800.00m, 25),
            Product.Rehydrate(3, "Wireless Headphones", "Noise cancelling headphones", 200.00m, 40));
    }
}
