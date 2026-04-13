using Products.Api.Models;

namespace Products.Api.Contracts;

public record ProductResponse(Guid Id, string Name, string Color, decimal Price, DateTimeOffset CreatedAtUtc)
{
    public static ProductResponse FromEntity(Product p) =>
        new(p.Id, p.Name, p.Color, p.Price, p.CreatedAtUtc);
}
