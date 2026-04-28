using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductsService.Application.Queries;
using ProductsService.Domain.Enums;

namespace ProductsService.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProductType? type)
    {
        var result = await mediator.Send(new GetProductsQuery(type));
        return Ok(new { data = result });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetProductQuery(id));
        return Ok(new { data = result });
    }
}
