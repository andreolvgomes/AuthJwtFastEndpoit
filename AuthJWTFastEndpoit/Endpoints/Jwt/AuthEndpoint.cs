using FastEndpoints;
using FastEndpoints.Security;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Jwt
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    [HttpPost("jwt/auth/login")]
    [AllowAnonymous]
    public class AuthEndpoint : Endpoint<LoginRequest>
    {
        public async override Task<object> ExecuteAsync(LoginRequest req, CancellationToken ct)
        {
            var ExpireAt = DateTime.UtcNow.AddMinutes(1);
            var token = JwtBearer.CreateToken(o =>
            {
                o.SigningKey = SecurityConstants.SigningJwt;
                o.ExpireAt = ExpireAt;
                o.User.Claims.Add(("UserName", req.Username));
            });

            return await Send.OkAsync(new
            {
                ExpireAt,
                Token = token
            }, ct);
        }
    }
}