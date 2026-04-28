using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;

namespace ProductsService.Domain.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllActiveAsync(ProductType? type = null);
    Task<Product?> GetByIdAsync(Guid id);
}
