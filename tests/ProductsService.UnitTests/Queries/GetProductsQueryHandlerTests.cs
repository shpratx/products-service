using NSubstitute;
using ProductsService.Application.Queries;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Enums;
using ProductsService.Domain.Interfaces;

namespace ProductsService.UnitTests.Queries;

public class GetProductsQueryHandlerTests
{
    private readonly IProductRepository _repo = Substitute.For<IProductRepository>();
    private readonly GetProductsQueryHandler _handler;

    public GetProductsQueryHandlerTests() => _handler = new GetProductsQueryHandler(_repo);

    [Fact]
    public async Task Handle_ReturnsAllActiveProducts()
    {
        var products = new List<Product>
        {
            CreateProduct("BridgeNow", ProductType.BridgeNow),
            CreateProduct("Cash", ProductType.Cash)
        };
        _repo.GetAllActiveAsync(Arg.Any<ProductType?>()).Returns(products);

        var result = await _handler.Handle(new GetProductsQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task Handle_MapsToProductDto()
    {
        var products = new List<Product> { CreateProduct("BridgeNow", ProductType.BridgeNow) };
        _repo.GetAllActiveAsync(Arg.Any<ProductType?>()).Returns(products);

        var result = await _handler.Handle(new GetProductsQuery(), CancellationToken.None);

        Assert.Equal("BridgeNow", result[0].Name);
        Assert.Equal(ProductType.BridgeNow, result[0].Type);
        Assert.Equal(1000m, result[0].MinAmount);
    }

    [Fact]
    public async Task Handle_FilterByType()
    {
        var products = new List<Product> { CreateProduct("Cash", ProductType.Cash) };
        _repo.GetAllActiveAsync(ProductType.Cash).Returns(products);

        var result = await _handler.Handle(new GetProductsQuery(ProductType.Cash), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(ProductType.Cash, result[0].Type);
    }

    [Fact]
    public async Task Handle_EmptyWhenNoActive()
    {
        _repo.GetAllActiveAsync(Arg.Any<ProductType?>()).Returns(new List<Product>());

        var result = await _handler.Handle(new GetProductsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    private static Product CreateProduct(string name, ProductType type) => new()
    {
        Id = Guid.NewGuid(), Name = name, Type = type, IsActive = true,
        MinAmount = 1000, MaxAmount = 50000, MinTenureMonths = 3, MaxTenureMonths = 60,
        ProfitRatePercent = 20, EarlyClosureFeePercent = 1, AdminFeePercent = 1,
        Description = $"{name} product", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
    };
}
