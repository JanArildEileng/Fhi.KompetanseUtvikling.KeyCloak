using Fhi.KompetanseUtvikling.AuthLib;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace Fhi.KompetanseUtvikling.RefitSecureApiClientLib
{
    public static class ServiceCollectionExtender
    {

        public static IServiceCollection AddSecureApiClient(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddHttpContextAccessor();

            services.AddTransient<AuthenticatedHttpClientHandler>();

            var secureApi = configuration["SECUREAPI_URL"];

            services.AddRefitClient<ISecureApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(secureApi);
            })
              .AddHttpMessageHandler<AuthenticatedHttpClientHandler>();
     
            services.AddSingleton<SecureWeatherClient>();
            services.AddSingleton<ClaimsClient>();


            return services;
        }
    }
}
