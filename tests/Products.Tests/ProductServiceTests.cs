using Microsoft.EntityFrameworkCore;
using Products.Api.Contracts;
using Products.Api.Data;
using Products.Api.Services;
using Xunit;

namespace Products.Tests;

public class ProductServiceTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_persists_product()
    {
        await using var db = CreateContext();
        var sut = new ProductService(db);

        var created = await sut.CreateAsync(new CreateProductRequest("Desk", "Oak", 199.99m));

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("Desk", created.Name);
        Assert.Equal("Oak", created.Color);
        Assert.Equal(199.99m, created.Price);
        Assert.Equal(1, await db.Products.CountAsync());
    }

    [Fact]
    public async Task GetAllAsync_without_color_returns_all_ordered_by_name()
    {
        await using var db = CreateContext();
        db.Products.AddRange(
            new Products.Api.Models.Product
            {
                Id = Guid.NewGuid(), Name = "B", Color = "Red", Price = 1, CreatedAtUtc = DateTimeOffset.UtcNow
            },
            new Products.Api.Models.Product
            {
                Id = Guid.NewGuid(), Name = "A", Color = "Blue", Price = 2, CreatedAtUtc = DateTimeOffset.UtcNow
            });
        await db.SaveChangesAsync();

        var sut = new ProductService(db);
        var list = await sut.GetAllAsync(null);

        Assert.Equal(2, list.Count);
        Assert.Equal(new[] { "A", "B" }, list.Select(p => p.Name));
    }

    [Fact]
    public async Task GetAllAsync_with_color_filters_case_sensitive_match()
    {
        await using var db = CreateContext();
        db.Products.AddRange(
            new Products.Api.Models.Product
            {
                Id = Guid.NewGuid(), Name = "X", Color = "Red", Price = 1, CreatedAtUtc = DateTimeOffset.UtcNow
            },
            new Products.Api.Models.Product
            {
                Id = Guid.NewGuid(), Name = "Y", Color = "Blue", Price = 2, CreatedAtUtc = DateTimeOffset.UtcNow
            });
        await db.SaveChangesAsync();

        var sut = new ProductService(db);
        var list = await sut.GetAllAsync("Blue");

        Assert.Single(list);
        Assert.Equal("Y", list[0].Name);
    }
}
