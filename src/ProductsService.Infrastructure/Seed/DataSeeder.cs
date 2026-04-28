using Microsoft.EntityFrameworkCore;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;
using ProductsService.Infrastructure.Persistence;

namespace ProductsService.Infrastructure.Seed;

public static class DataSeeder
{
    public static void Seed(ProductsDbContext context)
    {
        if (context.Products.IgnoreQueryFilters().Any()) return;

        var now = DateTime.UtcNow;
        context.Products.AddRange(
            new Product
            {
                Id = Guid.NewGuid(), Name = "BridgeNow Finance", Type = ProductType.BridgeNow,
                MinAmount = 4000m, MaxAmount = 30000m, MinTenureMonths = 24, MaxTenureMonths = 24,
                ProfitRatePercent = 27m, EarlyClosureFeePercent = 0m, AdminFeePercent = 0.5m,
                Description = "Short-term bridge financing solution with competitive rates.",
                KeySellingPoint = "No Early Closure Charges",
                IsActive = true, CreatedAt = now, UpdatedAt = now
            },
            new Product
            {
                Id = Guid.NewGuid(), Name = "Cash Finance", Type = ProductType.Cash,
                MinAmount = 5000m, MaxAmount = 250000m, MinTenureMonths = 3, MaxTenureMonths = 60,
                ProfitRatePercent = 20m, EarlyClosureFeePercent = 1m, AdminFeePercent = 1.5m,
                Description = "Flexible cash financing for personal and business needs.",
                IsActive = true, CreatedAt = now, UpdatedAt = now
            },
            new Product
            {
                Id = Guid.NewGuid(), Name = "Combo Finance", Type = ProductType.Combo,
                MinAmount = 10000m, MaxAmount = 500000m, MinTenureMonths = 6, MaxTenureMonths = 60,
                ProfitRatePercent = 18m, EarlyClosureFeePercent = 1.5m, AdminFeePercent = 1m,
                Description = "Combined financing package with the best of both worlds.",
                IsActive = true, CreatedAt = now, UpdatedAt = now
            });

        context.SaveChanges();
    }
}
