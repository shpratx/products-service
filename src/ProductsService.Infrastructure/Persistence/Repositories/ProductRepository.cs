using Microsoft.EntityFrameworkCore;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;
using ProductsService.Domain.Interfaces;

namespace ProductsService.Infrastructure.Persistence.Repositories;

public class ProductRepository(ProductsDbContext context) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllActiveAsync(ProductType? type = null)
    {
        var query = context.Products.Where(p => p.IsActive);
        if (type.HasValue) query = query.Where(p => p.Type == type.Value);
        return await query
            .OrderBy(p => p.Type == ProductType.BridgeNow ? 0 : 1)
            .ThenBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id) =>
        await context.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
}
