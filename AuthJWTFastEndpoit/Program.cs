using AuthJwtFastEndpoit;
using FastEndpoints;
using Microsoft.AspNetCore.Authentication;
using FastEndpoints.Swagger;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);

builder.Services.AddAuthentication(SecurityConstants.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"https://cognito-idp.{SecurityConstants.AwsRegion}.amazonaws.com/{SecurityConstants.UserPoolId}";
        //options.Audience = SecurityConstants.ClientId;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Authority,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidateAudience = false,//ValidateAudience = true,
            //ValidAudience = SecurityConstants.ClientId,
        };
    });

//builder.Services.AddAuthenticationJwtBearer(s => s.SigningKey = SecurityConstants.SigningJwt);
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthHandler>(SecurityConstants.ApiKeyScheme, null);

builder.Services.AddAuthorization();
builder.Services.AddDependencyInjection();

builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument();
   //.SwaggerDocument(o =>
   //{
   //    o.AutoTagPathSegmentIndex = 0;

   //    o.DocumentSettings = s =>
   //    {
   //        s.Title = "Admin Séculos API";
   //        s.Version = "v1";
   //    };
   //});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints();

//https://localhost:????/swagger
app.UseSwaggerGen();

app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});

//app.MapGet("/", () => "Welcome to running ASP.NET Core Minimal API on AWS Lambda");

app.Run();
