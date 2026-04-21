using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace Fhi.KompetanseUtvikling.AuthLib
{
    public static class JwtBearerAuthenticationSupport
    {
        public static IServiceCollection AddJwtBearerAuthenticationSupport(this IServiceCollection services, IConfiguration configuration)
        {
            AddAuthentication(services, configuration);
            AddAuthorization(services, configuration);
            return services;
        }

        private static void AddAuthentication(IServiceCollection services, IConfiguration configuration)
        {

           var authority = configuration["JwtBearerAuthenticationSupport:Authority"]!;
           var audience = configuration["JwtBearerAuthenticationSupport:Audience"]!;

           services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
          .AddJwtBearer(options =>
          {
              options.Authority = configuration["OAUTH2SERVER_URL"] + authority;// "/realms/KompetanseUtvikling";
              // 'Audience' må matche Client ID eller Audience-mappingen i Keycloak
              options.Audience = audience;// "KompetanseUtviklingResourceServer";

              // Påkrevd hvis du ikke kjører HTTPS lokalt (kun for utvikling)
              options.RequireHttpsMetadata = false;

              //for logging
              options.Events = new JwtBearerEvents
              {
                  OnAuthenticationFailed = context =>
                  {
                      Log.Error($"Autentisering feilet: {context.Exception.Message}");
                      return Task.CompletedTask;
                  },
                  OnTokenValidated = context =>
                  {
                      Log.Information("Token ble suksessfullt validert!");
                      return Task.CompletedTask;
                  },
                  OnForbidden = context =>
                  {
                      Log.Error("Tilgang nektet (Forbidden) - sjekk scopes/policies.");
                      return Task.CompletedTask;
                  }
              };

              options.TokenValidationParameters = new TokenValidationParameters
              {
                  ValidateIssuer = true,
                  ValidateAudience = true,
                  ValidateLifetime = true,
                  // Sørger for at vi stoler på signaturen fra Keycloak
                  SignatureValidator = delegate (string token, TokenValidationParameters parameters)
                  {
                      var jwt = new Microsoft.IdentityModel.JsonWebTokens.JsonWebToken(token);
                      return jwt;
                  }
              };
           });

        } //AddAuthentication


        private static void AddAuthorization(IServiceCollection services, IConfiguration configuration)
        {
            var scope = configuration["JwtBearerAuthenticationSupport:Scope"]!;

            services.AddAuthorization(options =>
            {
                // Vi definerer en "Policy" som krever at scopet 'secret-api-scope' er tilstede
                //options.AddPolicy("M2MPolicy", policy => 
                //    policy.RequireClaim("scope", "secret-api-scope"));

                options.AddPolicy("M2MPolicy", policy =>
                  policy.RequireAssertion(context =>
                      context.User.HasClaim(c =>
                          c.Type == "scope" && c.Value.Split(' ').Contains(scope))));// Contains("secret-api-scope"))));
            });
        } //AddAuthorization
    }
}
