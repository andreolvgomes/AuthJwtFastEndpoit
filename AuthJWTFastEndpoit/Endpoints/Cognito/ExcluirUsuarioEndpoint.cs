using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class ExcluirUsuarioRequest
{
    public string Email { get; set; } = null!;
}

[HttpPost("auth/excluir")]
[AllowAnonymous]
public class ExcluirUsuarioEndpoint : Endpoint<ExcluirUsuarioRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public ExcluirUsuarioEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(ExcluirUsuarioRequest req, CancellationToken ct)
    {
        try
        {
            var deleteRequest = new AdminDeleteUserRequest
            {
                UserPoolId = SecurityConstants.UserPoolId,
                Username = req.Email
            };

            await _cognito.AdminDeleteUserAsync(deleteRequest, ct);

            return await this.Ok(new { Mensagem = "Usuário excluído permanentemente do Cognito." }, ct);
        }
        catch (UserNotFoundException)
        {
            return await this.NotFound("Usuário não encontrado.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.NotFound(ex.Message, ct);
        }
    }
}