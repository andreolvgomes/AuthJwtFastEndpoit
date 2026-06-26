using Microsoft.AspNetCore.Authorization;

namespace AuthJwtFastEndpoit;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class ApiKeyAuthorizeAttribute : AuthorizeAttribute
{
    public ApiKeyAuthorizeAttribute()
    {
        AuthenticationSchemes = SecurityConstants.ApiKeyScheme;
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class JwtAuthorizeAttribute : AuthorizeAttribute
{
    public JwtAuthorizeAttribute()
    {
        AuthenticationSchemes = SecurityConstants.JwtBearerScheme;
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class AppAuthorizeAttribute : AuthorizeAttribute
{
    public AppAuthorizeAttribute()
    {
        AuthenticationSchemes = $"{SecurityConstants.JwtBearerScheme},{SecurityConstants.ApiKeyScheme}";
    }
}
