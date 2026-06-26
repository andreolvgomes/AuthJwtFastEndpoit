using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints;

[HttpGet("produtos")]
public class ProdutosEndpoint : EndpointWithoutRequest
{
    public async override Task<object?> ExecuteAsync(CancellationToken ct)
    {
        return Send.OkAsync(new
        {
            Codigo = Guid.NewGuid().ToString(),
            Name = "Monitor LG 29'"
        });
    }
}

[HttpGet("clientes")]
//[Authorize(AuthenticationSchemes = SecurityConstants.ApiKeyScheme)]
[ApiKeyAuthorize()]
public class ClientesEndpoint : EndpointWithoutRequest
{
    public async override Task<object?> ExecuteAsync(CancellationToken ct)
    {
        return Send.OkAsync(new
        {
            Codigo = Guid.NewGuid().ToString(),
            Name = "André Oliveira Gomes"
        });
    }
}

[HttpGet("vendedores")]
[AllowAnonymous]
public class VendedoresEndpoint : EndpointWithoutRequest
{
    public async override Task<object?> ExecuteAsync(CancellationToken ct)
    {
        return Send.OkAsync(new
        {
            Codigo = Guid.NewGuid().ToString(),
            Name = "André Oliveira Gomes"
        });
    }
}