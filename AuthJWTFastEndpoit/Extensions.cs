using FastEndpoints;

namespace AuthJwtFastEndpoit
{
    public static class Extensions
    {
        public async static Task<object?> BadRequest(this IEndpoint endpoint, string message, CancellationToken ct = default)
        {
            return await endpoint.HttpContext.Response.SendAsync(new
            {
                message = message
            }, statusCode: 400, cancellation: ct);
        }

        public async static Task<object?> NotFound(this IEndpoint endpoint, string message, CancellationToken ct = default)
        {
            return await endpoint.HttpContext.Response.SendAsync(new
            {
                message = message
            }, statusCode: 404, cancellation: ct);
        }

        public async static Task<object?> Ok(this IEndpoint endpoint, object data, CancellationToken ct = default)
        {
            return await endpoint.HttpContext.Response.SendOkAsync(data, cancellation: ct);
        }

        public async static Task<object?> Unauthorized(this IEndpoint endpoint, object data, CancellationToken ct = default)
        {
            return await endpoint.HttpContext.Response.SendAsync(data, statusCode: 401, cancellation: ct);
        }
    }
}
