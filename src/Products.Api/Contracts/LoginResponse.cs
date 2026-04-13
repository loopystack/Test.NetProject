namespace Products.Api.Contracts;

public record LoginResponse(string Token, DateTimeOffset ExpiresAtUtc);
