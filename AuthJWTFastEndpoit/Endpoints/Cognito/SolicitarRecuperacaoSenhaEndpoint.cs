using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class SolicitarRecuperacaoRequest
{
    public string Email { get; set; } = null!;
}

[HttpPost("auth/esqueci-senha/solicitar")]
[AllowAnonymous]
public class SolicitarRecuperacaoSenhaEndpoint : Endpoint<SolicitarRecuperacaoRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public SolicitarRecuperacaoSenhaEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(SolicitarRecuperacaoRequest req, CancellationToken ct)
    {
        try
        {
            var forgotPasswordRequest = new ForgotPasswordRequest
            {
                ClientId = SecurityConstants.ClientId,
                Username = req.Email
            };

            await _cognito.ForgotPasswordAsync(forgotPasswordRequest, ct);

            return await this.Ok(new { mensagem = "Código de recuperação enviado para o e-mail informado." }, ct);
        }
        catch (UserNotFoundException)
        {
            return await this.Ok(new { mensagem = "Se o e-mail existir no nosso sistema, um código foi enviado." }, ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}