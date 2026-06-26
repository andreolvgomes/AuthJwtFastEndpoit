using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime.CredentialManagement;

namespace AuthJwtFastEndpoit
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
        {
#if DEBUG
            var chain = new CredentialProfileStoreChain();
            if (chain.TryGetAWSCredentials("taskhere", out var credentials))
                services.AddSingleton<IAmazonCognitoIdentityProvider>(new AmazonCognitoIdentityProviderClient(credentials, RegionEndpoint.SAEast1));
#else
            services.AddSingleton<IAmazonCognitoIdentityProvider, AmazonCognitoIdentityProviderClient>();
#endif
            return services;
        }
    }
}