using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductsService.Domain.Entities;

namespace ProductsService.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.KeySellingPoint).HasMaxLength(500);
        builder.Property(p => p.MinAmount).HasPrecision(18, 2);
        builder.Property(p => p.MaxAmount).HasPrecision(18, 2);
        builder.Property(p => p.ProfitRatePercent).HasPrecision(5, 2);
        builder.Property(p => p.EarlyClosureFeePercent).HasPrecision(5, 2);
        builder.Property(p => p.AdminFeePercent).HasPrecision(5, 2);
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
