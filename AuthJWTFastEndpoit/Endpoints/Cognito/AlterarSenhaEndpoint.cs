using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class AlterarSenhaRequest
{
    public string AccessToken { get; set; } = null!;
    public string SenhaAtual { get; set; } = null!;
    public string NovaSenha { get; set; } = null!;
}

[HttpPost("auth/alterar-senha")]
[AllowAnonymous]
public class AlterarSenhaEndpoint : Endpoint<AlterarSenhaRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public AlterarSenhaEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(AlterarSenhaRequest req, CancellationToken ct)
    {
        try
        {
            var changePasswordRequest = new ChangePasswordRequest
            {
                AccessToken = req.AccessToken,
                PreviousPassword = req.SenhaAtual,
                ProposedPassword = req.NovaSenha
            };

            await _cognito.ChangePasswordAsync(changePasswordRequest, ct);

            return await this.Ok(new { Mensagem = "Senha alterada com sucesso!" }, ct);
        }
        catch (NotAuthorizedException)
        {
            return await this.Unauthorized("A senha atual indicada está incorreta ou a sessão expirou.", ct);
        }
        catch (InvalidPasswordException)
        {
            return await this.BadRequest("A nova senha não cumpre as regras de complexidade do sistema.", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}