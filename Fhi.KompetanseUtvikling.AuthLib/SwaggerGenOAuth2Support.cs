using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Serilog;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;


namespace Fhi.KompetanseUtvikling.AuthLib
{
    public static class SwaggerGenOAuth2Support
    {

        public static IServiceCollection AddSwaggerGenOAuth2Support(this IServiceCollection services, IConfiguration configuration)
        {


            var keycloakConfig = configuration.GetSection("Keycloak");
            var oauth2ServerUrl = configuration["OAUTH2SERVER_URL"];
            var swaggerConfig = configuration.GetSection("Swagger");
            

            Log.Information("Authority: " +oauth2ServerUrl+keycloakConfig["Authority"]);
            Log.Information("Audience: " +keycloakConfig["Audience"]);


            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new() { Title =swaggerConfig["Title"], Version = "v1" });
            });



            services.AddSwaggerGen(c =>
             {
                 c.AddSecurityDefinition("keycloak", new OpenApiSecurityScheme
                 {
                     Type = SecuritySchemeType.OAuth2,
                     Flows = new OpenApiOAuthFlows
                     {
                         AuthorizationCode = new OpenApiOAuthFlow
                         {
                             AuthorizationUrl = new Uri(oauth2ServerUrl + keycloakConfig["Authorization"]),
                             TokenUrl = new Uri(oauth2ServerUrl + keycloakConfig["Token"]),
                             Scopes = new Dictionary<string, string>
                             {
                                 { "openid", "OpenID" },
                                 { "profile", "Profile" },
                                 { "secret-api-scope", "Secret-api-scope" }


                                 
                             }
                         }
                     }
                 });

                 c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
                 {
                     {
                         new OpenApiSecuritySchemeReference("keycloak",doc),
                         []
                     }
                 });


             });

            return services;
        }

        public static WebApplication UseSwaggerWithOAuth2Support(this WebApplication app, IConfiguration configuration)
        {
            var keycloakConfig = configuration.GetSection("Keycloak");

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "OAuth2 Secure Api");
                c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
   
                c.OAuthUsePkce();
                c.OAuthClientId(keycloakConfig["ClientId"]);

                /*
                c.ConfigObject.AdditionalItems["persistAuthorization"] = true;
                c.EnablePersistAuthorization();
                c.ConfigObject.AdditionalItems["usePkceWithAuthorizationCodeGrant"] = true;
                c.OAuthScopes("openid", "profile");
                */

            });


            return app;
        }

    }
}


