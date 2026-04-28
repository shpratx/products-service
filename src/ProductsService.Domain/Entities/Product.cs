using ProductsService.Domain.Enums;

namespace ProductsService.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductType Type { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTenureMonths { get; set; }
    public int MaxTenureMonths { get; set; }
    public decimal ProfitRatePercent { get; set; }
    public decimal EarlyClosureFeePercent { get; set; }
    public decimal AdminFeePercent { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? KeySellingPoint { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
