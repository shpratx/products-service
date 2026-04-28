using MediatR;
using ProductsService.Application.DTOs;
using ProductsService.Domain.Enums;
using ProductsService.Domain.Interfaces;

namespace ProductsService.Application.Queries;

public record GetProductsQuery(ProductType? Type = null) : IRequest<IReadOnlyList<ProductDto>>;

public class GetProductsQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await repository.GetAllActiveAsync(request.Type);
        return products.Select(ProductDto.FromEntity).ToList();
    }
}
