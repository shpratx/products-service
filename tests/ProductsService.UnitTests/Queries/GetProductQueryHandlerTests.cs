using NSubstitute;
using ProductsService.Application.Queries;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;
using ProductsService.Domain.Interfaces;

namespace ProductsService.UnitTests.Queries;

public class GetProductQueryHandlerTests
{
    private readonly IProductRepository _repo = Substitute.For<IProductRepository>();
    private readonly GetProductQueryHandler _handler;

    public GetProductQueryHandlerTests() => _handler = new GetProductQueryHandler(_repo);

    [Fact]
    public async Task Handle_Found_ReturnsProduct()
    {
        var id = Guid.NewGuid();
        var product = new Product
        {
            Id = id, Name = "BridgeNow", Type = ProductType.BridgeNow, IsActive = true,
            MinAmount = 4000, MaxAmount = 30000, MinTenureMonths = 24, MaxTenureMonths = 24,
            ProfitRatePercent = 27, EarlyClosureFeePercent = 0, AdminFeePercent = 0.5m,
            Description = "Test", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        _repo.GetByIdAsync(id).Returns(product);

        var result = await _handler.Handle(new GetProductQuery(id), CancellationToken.None);

        Assert.Equal(id, result.Id);
        Assert.Equal("BridgeNow", result.Name);
        Assert.Equal(24, result.MinTenureMonths);
        Assert.Equal(24, result.MaxTenureMonths);
    }

    [Fact]
    public async Task Handle_NotFound_Throws()
    {
        var id = Guid.NewGuid();
        _repo.GetByIdAsync(id).Returns((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _handler.Handle(new GetProductQuery(id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_MapsAllDtoFields()
    {
        var id = Guid.NewGuid();
        var product = new Product
        {
            Id = id, Name = "Cash", Type = ProductType.Cash, IsActive = true,
            MinAmount = 5000, MaxAmount = 250000, MinTenureMonths = 3, MaxTenureMonths = 60,
            ProfitRatePercent = 20, EarlyClosureFeePercent = 1, AdminFeePercent = 1.5m,
            Description = "Cash product", KeySellingPoint = null,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        _repo.GetByIdAsync(id).Returns(product);

        var result = await _handler.Handle(new GetProductQuery(id), CancellationToken.None);

        Assert.Equal(ProductType.Cash, result.Type);
        Assert.Equal(5000m, result.MinAmount);
        Assert.Equal(250000m, result.MaxAmount);
        Assert.Equal(3, result.MinTenureMonths);
        Assert.Equal(60, result.MaxTenureMonths);
        Assert.Equal(20m, result.ProfitRatePercent);
        Assert.Equal(1m, result.EarlyClosureFeePercent);
        Assert.Equal(1.5m, result.AdminFeePercent);
        Assert.Null(result.KeySellingPoint);
    }
}
