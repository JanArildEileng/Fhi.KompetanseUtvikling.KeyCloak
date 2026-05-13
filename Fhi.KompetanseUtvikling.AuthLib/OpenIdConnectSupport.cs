using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Serilog;

namespace Fhi.KompetanseUtvikling.AuthLib
{
    public static class OpenIdConnectSupport
    {
        public static IServiceCollection AddOpenIdConnectSupport(this IServiceCollection services, IConfiguration Configuration,ILogger logger)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.Cookie.Name = Configuration["OpenIdConnecAuthenticationSupport:CookieName"];
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            })
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.Authority = Configuration["OAUTH2SERVER_URL"] + Configuration["OpenIdConnecAuthenticationSupport:Authority"];// "/realms/KompetanseUtvikling";
                options.ClientId = Configuration["OpenIdConnecAuthenticationSupport:ClientId"];
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.SaveTokens = true;
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.UsePkce = true;
                options.RequireHttpsMetadata = false;
                options.CallbackPath = "/signin-oidc";
                options.PushedAuthorizationBehavior =
                        PushedAuthorizationBehavior.Disable;



                // Log token response
                options.Events = new OpenIdConnectEvents
                {

                     OnRedirectToIdentityProviderForSignOut = async context =>
                    {
                        var idToken = await context.HttpContext.GetTokenAsync("id_token");

                        if (!string.IsNullOrEmpty(idToken))
                        {
                            context.ProtocolMessage.IdTokenHint = idToken;
                        }
                    },




                    OnTokenResponseReceived = context =>
                    {
                        logger.Information("Token response received. Access token: {AccessToken}", context.TokenEndpointResponse.AccessToken);
                        logger.Information("Token response received. Refresh token: {RefreshToken}", context.TokenEndpointResponse.RefreshToken);
                        var allClaims = string.Join(", ", context.TokenEndpointResponse.Parameters.Select(p => $"{p.Key}: {p.Value}"));
                        logger.Information("Token response received. All claims: {AllClaims} : {time}", allClaims, DateTime.Now);
                        return Task.CompletedTask;
                    }
                };

            });

            return services;
        }
    }
}


