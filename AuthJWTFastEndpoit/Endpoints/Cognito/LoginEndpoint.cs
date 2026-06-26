using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class LoginRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

[HttpPost("auth/login")]
[AllowAnonymous]
public class LoginEndpoint : Endpoint<LoginRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public LoginEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(LoginRequest req, CancellationToken ct)
    {
        try
        {
            var authRequest = new InitiateAuthRequest
            {
                AuthFlow = AuthFlowType.USER_PASSWORD_AUTH,
                ClientId = SecurityConstants.ClientId,
                AuthParameters = new Dictionary<string, string>
                {
                    { "USERNAME", req.Email },
                    { "PASSWORD", req.Password }
                }
            };

            var response = await _cognito.InitiateAuthAsync(authRequest, ct);

            if (response.ChallengeName == ChallengeNameType.NEW_PASSWORD_REQUIRED)
            {
                return await this.Ok(new
                {
                    RequerNovaSenha = true,
                    response.Session
                }, ct);
            }

            if (response.AuthenticationResult != null)
            {
                return await Send.OkAsync(new
                {
                    RequerNovaSenha = false,
                    response.AuthenticationResult.IdToken,
                    response.AuthenticationResult.AccessToken,
                    response.AuthenticationResult.RefreshToken
                }, ct);
            }

            return await this.BadRequest("Erro inesperado ao realizar a autenticação.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}