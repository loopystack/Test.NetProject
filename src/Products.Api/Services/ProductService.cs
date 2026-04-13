using Microsoft.EntityFrameworkCore;
using Products.Api.Contracts;
using Products.Api.Data;
using Products.Api.Models;

namespace Products.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Product> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Color = request.Color.Trim(),
            Price = request.Price,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(string? color, CancellationToken cancellationToken = default)
    {
        var query = _db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(color))
        {
            var c = color.Trim();
            query = query.Where(p => p.Color == c);
        }

        return await query.OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }
}
