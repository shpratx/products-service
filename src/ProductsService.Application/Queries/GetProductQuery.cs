using MediatR;
using ProductsService.Application.DTOs;
using ProductsService.Domain.Interfaces;

namespace ProductsService.Application.Queries;

public record GetProductQuery(Guid Id) : IRequest<ProductDto>;

public class GetProductQueryHandler(IProductRepository repository)
    : IRequestHandler<GetProductQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.Id)
            ?? throw new KeyNotFoundException($"Product with ID '{request.Id}' not found.");
        return ProductDto.FromEntity(product);
    }
}
