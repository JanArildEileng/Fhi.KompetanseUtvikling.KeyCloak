using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib
{
    public static class ServiceCollectionExtender
    {

        public static IServiceCollection AddResourceClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ClientCredentialsFlowAuthHeaderHandler>();
            var resourceApiUrl = configuration["RESOURCE_URL"];

            services.AddRefitClient<IResourceApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(resourceApiUrl);
            })
            .AddHttpMessageHandler<ClientCredentialsFlowAuthHeaderHandler>();

            services.AddSingleton<ResourceClient>();
            return services;
        }
    }
}
