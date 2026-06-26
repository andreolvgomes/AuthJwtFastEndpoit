using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class BloquearUsuarioRequest
{
    public string Email { get; set; } = null!;
    public bool Bloquear { get; set; }
}

[HttpPost("auth/bloquear")]
[AllowAnonymous]
public class BloquearUsuarioEndpoint : Endpoint<BloquearUsuarioRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public BloquearUsuarioEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(BloquearUsuarioRequest req, CancellationToken ct)
    {
        try
        {
            if (req.Bloquear)
            {
                var disableRequest = new AdminDisableUserRequest
                {
                    UserPoolId = SecurityConstants.UserPoolId,
                    Username = req.Email
                };

                await _cognito.AdminDisableUserAsync(disableRequest, ct);
                return await this.Ok(new { Mensagem = "Usuário desativado com sucesso. Acesso bloqueado!" }, ct);
            }
            else
            {
                var enableRequest = new AdminEnableUserRequest
                {
                    UserPoolId = SecurityConstants.UserPoolId,
                    Username = req.Email
                };

                await _cognito.AdminEnableUserAsync(enableRequest, ct);

                return await this.Ok(new { Mensagem = "Usuário reativado com sucesso. Acesso liberado!" }, ct);
            }
        }
        catch (UserNotFoundException)
        {
            return await this.NotFound("Usuário não encontrado no Cognito.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}