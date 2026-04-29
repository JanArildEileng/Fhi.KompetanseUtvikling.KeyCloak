using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var Configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", false, true)
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", true)
    .AddEnvironmentVariables()
    .Build();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(Configuration)
    .Enrich.FromLogContext()
 //   .Enrich.WithComputed("SourceContextName", "Substring(SourceContext, LastIndexOf(SourceContext, '.') + 1)")
    .CreateLogger();

Log.Information("OAUTH2SERVER_URL: " +Configuration["OAUTH2SERVER_URL"]);

var keycloakConfig = Configuration.GetSection("Keycloak");
var oauth2ServerUrl = Configuration["OAUTH2SERVER_URL"];

Log.Information("Authority: " +oauth2ServerUrl+keycloakConfig["Authority"]);
Log.Information("Audience: " +keycloakConfig["Audience"]);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "OAuth2 Secure Api", Version = "v1" });
});


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = oauth2ServerUrl+keycloakConfig["Authority"];
        options.Audience = keycloakConfig["Audience"];
        options.RequireHttpsMetadata = false; // kun for dev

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

        options.TokenValidationParameters = new()
        {
            ValidateAudience = true, //test
            ValidateIssuer = true,
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddSwaggerGen(c =>
{
  c.AddSecurityDefinition("keycloak", new OpenApiSecurityScheme
{
    Type = SecuritySchemeType.OAuth2,
    Flows = new OpenApiOAuthFlows
    {
        AuthorizationCode = new OpenApiOAuthFlow
        {
            AuthorizationUrl = new Uri(oauth2ServerUrl+keycloakConfig["Authorization"]),
            TokenUrl = new Uri(oauth2ServerUrl+keycloakConfig["Token"]),
            Scopes = new Dictionary<string, string>
            {
                { "openid", "OpenID" },
                { "profile", "Profile" }
            }
        }
    }
});

    c.AddSecurityRequirement(doc=>new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("keycloak",doc),
            []
        }
    });


});


var app = builder.Build();

app.MapDefaultEndpoints();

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




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   // app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();

