using Products.Api.Contracts;
using Products.Api.Models;

namespace Products.Api.Services;

public interface IProductService
{
    Task<Product> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllAsync(string? color, CancellationToken cancellationToken = default);
}
