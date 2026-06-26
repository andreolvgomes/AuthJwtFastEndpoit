using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using FastEndpoints;
using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit.Endpoints.Cognito;

public class CriarUsuarioRequest
{
    public string Email { get; set; }
}

[HttpPost("auth/usuarios")]
[AllowAnonymous]
public class CriarUsuarioEndpoint : Endpoint<CriarUsuarioRequest>
{
    private readonly IAmazonCognitoIdentityProvider _cognito;

    public CriarUsuarioEndpoint(IAmazonCognitoIdentityProvider cognito)
    {
        _cognito = cognito;
    }

    public async override Task<object?> ExecuteAsync(CriarUsuarioRequest req, CancellationToken ct)
    {
        try
        {
            var createUserRequest = new AdminCreateUserRequest
            {
                UserPoolId = SecurityConstants.UserPoolId,
                Username = req.Email,
                UserAttributes = new List<AttributeType>
                {
                    new AttributeType { Name = "email", Value = req.Email },
                    new AttributeType { Name = "email_verified", Value = "true" }
                },
                DesiredDeliveryMediums = new List<string> { "EMAIL" }
            };

            var response = await _cognito.AdminCreateUserAsync(createUserRequest, ct);

            var subId = response.User.Attributes.FirstOrDefault(a => a.Name == "sub")?.Value;

            if (string.IsNullOrEmpty(subId))
                return await this.BadRequest($"Não foi possível obter o SUB do Cognito", ct);

            return await this.Ok(new
            {
                CognitoSub = subId
            }, ct);
        }
        catch (AmazonCognitoIdentityProviderException ex)
        {
            return await this.BadRequest(ex.Message, ct);
        }
    }
}
