using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class AlterarSenhaTemporariaRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Session { get; set; } = null!;
}

[HttpPost("auth/alterar-senha-temporaria")]
[AllowAnonymous]
public class AlterarSenhaTemporariaEndpoint : Endpoint<AlterarSenhaTemporariaRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public AlterarSenhaTemporariaEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(AlterarSenhaTemporariaRequest req, CancellationToken ct)
    {
        try
        {
            var challengeRequest = new RespondToAuthChallengeRequest
            {
                ClientId = SecurityConstants.ClientId,
                ChallengeName = ChallengeNameType.NEW_PASSWORD_REQUIRED,
                Session = req.Session,
                ChallengeResponses = new Dictionary<string, string>
                {
                    { "USERNAME", req.Email },
                    { "NEW_PASSWORD", req.Password }
                }
            };

            var response = await _cognito.RespondToAuthChallengeAsync(challengeRequest, ct);

            if (response.AuthenticationResult != null)
            {
                return await this.Ok(new
                {
                    response.AuthenticationResult.IdToken,
                    response.AuthenticationResult.AccessToken,
                    response.AuthenticationResult.RefreshToken
                }, ct);
            }

            return await this.BadRequest("Não foi possível concluir a autenticação após a alteração de senha.", ct);
        }
        catch (InvalidPasswordException)
        {
            return await this.BadRequest("A nova senha não cumpre os requisitos de complexidade definidos no Cognito (ex: maiúsculas, números, símbolos).", ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest($"Erro ao alterar senha temporária: {ex.Message}", ct);
        }
    }
}