using Microsoft.Extensions.Options;
using Products.Api.Options;
using Products.Api.Services;
using Xunit;

namespace Products.Tests;

public class JwtTokenServiceTests
{
    [Fact]
    public void CreateToken_returns_non_empty_jwt()
    {
        var options = Options.Create(new JwtOptions
        {
            Key = "DevelopmentKey_MustBeAtLeast32CharactersLong!",
            Issuer = "ProductsApi",
            Audience = "ProductsApiClients",
            ExpiryMinutes = 60
        });
        var sut = new JwtTokenService(options);

        var (token, expires) = sut.CreateToken("alice");

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.True(token.Count(c => c == '.') >= 2);
        Assert.True(expires > DateTimeOffset.UtcNow);
    }
}
