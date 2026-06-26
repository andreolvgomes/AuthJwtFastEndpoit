using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class ConfirmarRecuperacaoRequest
{
    public string Email { get; set; } = null!;
    public string CodigoConfirmacao { get; set; } = null!;
    public string NovaSenha { get; set; } = null!;
}

[HttpPost("auth/esqueci-senha/confirmar")]
[AllowAnonymous]
public class ConfirmarRecuperacaoSenhaEndpoint : Endpoint<ConfirmarRecuperacaoRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public ConfirmarRecuperacaoSenhaEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(ConfirmarRecuperacaoRequest req, CancellationToken ct)
    {
        try
        {
            var confirmForgotPasswordRequest = new ConfirmForgotPasswordRequest
            {
                ClientId = SecurityConstants.ClientId,
                Username = req.Email,
                ConfirmationCode = req.CodigoConfirmacao,
                Password = req.NovaSenha
            };

            await _cognito.ConfirmForgotPasswordAsync(confirmForgotPasswordRequest, ct);

            return await this.Ok(new { Mensagem = "Senha redefinida com sucesso! Já pode fazer login." }, ct);
        }
        catch (CodeMismatchException)
        {
            return await this.BadRequest("O código de confirmação está incorreto ou expirou.", ct);
        }
        catch (InvalidPasswordException)
        {
            return await this.BadRequest("A nova senha não cumpre os requisitos de complexidade.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}