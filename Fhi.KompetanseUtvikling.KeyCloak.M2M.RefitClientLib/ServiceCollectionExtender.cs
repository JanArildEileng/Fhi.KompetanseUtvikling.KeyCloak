using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib
{
    public static class ServiceCollectionExtender
    {

        public static IServiceCollection AddResourceClient(this IServiceCollection services, IConfiguration configuration)
        {

            // var connectHkrHelseBasis = configuration["ConnectionStrings:InnsynLogg"];
            var resourceApiUrl = configuration["RESOURCE_URL"];

            services.AddRefitClient<IResourceApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(resourceApiUrl);
            });



            services.AddSingleton<ResourceClient>();

            return services;

        }
    }
}
