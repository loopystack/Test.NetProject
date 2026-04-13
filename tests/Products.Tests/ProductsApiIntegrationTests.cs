using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Products.Api.Contracts;
using Xunit;

namespace Products.Tests;

public class ProductsApiIntegrationTests : IClassFixture<ProductsApiFactory>
{
    private readonly ProductsApiFactory _factory;
    private readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public ProductsApiIntegrationTests(ProductsApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_returns_OK()
    {
        using var client = _factory.CreateClient();
        var res = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadAsStringAsync();
        Assert.Contains("OK", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Products_without_token_returns_401()
    {
        using var client = _factory.CreateClient();
        var res = await client.GetAsync("/api/products");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Create_product_flow()
    {
        using var client = _factory.CreateClient();

        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("u1", "p1"));
        login.EnsureSuccessStatusCode();
        var tokenBody = await login.Content.ReadFromJsonAsync<LoginResponse>(_json);
        Assert.NotNull(tokenBody);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokenBody.Token);

        var create = await client.PostAsJsonAsync("/api/products",
            new CreateProductRequest("Chair", "Green", 49m));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var list = await client.GetFromJsonAsync<List<ProductResponse>>("/api/products", _json);
        Assert.NotNull(list);
        Assert.Single(list);
        Assert.Equal("Chair", list[0].Name);
        Assert.Equal("Green", list[0].Color);

        var greenOnly = await client.GetFromJsonAsync<List<ProductResponse>>("/api/products?color=Green", _json);
        Assert.NotNull(greenOnly);
        Assert.Single(greenOnly);

        var redOnly = await client.GetFromJsonAsync<List<ProductResponse>>("/api/products?color=Red", _json);
        Assert.NotNull(redOnly);
        Assert.Empty(redOnly);
    }
}
