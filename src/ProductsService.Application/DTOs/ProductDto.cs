using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;

namespace ProductsService.Application.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    ProductType Type,
    decimal MinAmount,
    decimal MaxAmount,
    int MinTenureMonths,
    int MaxTenureMonths,
    decimal ProfitRatePercent,
    decimal EarlyClosureFeePercent,
    decimal AdminFeePercent,
    string Description,
    string? KeySellingPoint,
    bool IsActive)
{
    public static ProductDto FromEntity(Product p) => new(
        p.Id, p.Name, p.Type, p.MinAmount, p.MaxAmount,
        p.MinTenureMonths, p.MaxTenureMonths, p.ProfitRatePercent,
        p.EarlyClosureFeePercent, p.AdminFeePercent, p.Description,
        p.KeySellingPoint, p.IsActive);
}
