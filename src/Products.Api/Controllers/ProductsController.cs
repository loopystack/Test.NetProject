using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Api.Contracts;
using Products.Api.Services;

namespace Products.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest? request, CancellationToken cancellationToken)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Color) ||
            request.Price < 0)
        {
            return BadRequest("Name, Color are required and Price must be non-negative.");
        }

        var created = await _products.CreateAsync(request, cancellationToken);
        var body = ProductResponse.FromEntity(created);
        return Created($"/api/products/{created.Id}", body);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll([FromQuery] string? color, CancellationToken cancellationToken)
    {
        var list = await _products.GetAllAsync(color, cancellationToken);
        var result = list.Select(ProductResponse.FromEntity).ToList();
        return Ok(result);
    }
}
