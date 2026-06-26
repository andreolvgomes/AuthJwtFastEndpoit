using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = null!;
}

[HttpPost("auth/refresh")]
[AllowAnonymous]
public class RefreshTokenEndpoint : Endpoint<RefreshTokenRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public RefreshTokenEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(RefreshTokenRequest req, CancellationToken ct)
    {
        try
        {
            var refreshRequest = new InitiateAuthRequest
            {
                AuthFlow = AuthFlowType.REFRESH_TOKEN_AUTH,
                ClientId = SecurityConstants.ClientId,
                AuthParameters = new Dictionary<string, string>
                {
                    { "REFRESH_TOKEN", req.RefreshToken }
                }
            };

            var response = await _cognito.InitiateAuthAsync(refreshRequest, ct);

            if (response.AuthenticationResult != null)
            {
                return await this.Ok(new
                {
                    response.AuthenticationResult.IdToken,
                    response.AuthenticationResult.AccessToken,
                    response.AuthenticationResult.ExpiresIn,
                }, ct);
            }

            return await this.BadRequest("Não foi possível renovar o token.", ct);
        }
        catch (NotAuthorizedException)
        {
            return await this.Unauthorized("Sessão expirada ou inválida. Por favor, faça login novamente.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}