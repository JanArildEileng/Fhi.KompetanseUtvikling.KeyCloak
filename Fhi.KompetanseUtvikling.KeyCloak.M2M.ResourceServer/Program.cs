using Fhi.KompetanseUtvikling.KeyCloak.M2M.ResourceServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Runtime.CompilerServices;

var builder = WebApplication.CreateBuilder(args);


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

Log.Information("OAUTH2SERVER_URL: " + Configuration["OAUTH2SERVER_URL"]);

builder.Logging.ClearProviders();
builder.Host.UseSerilog();


builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "M2M Resource Server   ", Version = "v1" });
});



builder.Services.AddOAuth2M2MServerSupport(Configuration);

//// 1. Konfigurer Autentisering
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.Authority = Configuration["KEYCLOAK_URL"]+ "/realms/KompetanseUtvikling";
//        // 'Audience' må matche Client ID eller Audience-mappingen i Keycloak
//        options.Audience = "KompetanseUtviklingResourceServer";

//        // Påkrevd hvis du ikke kjører HTTPS lokalt (kun for utvikling)
//        options.RequireHttpsMetadata = false;

//        //for logging
//        options.Events = new JwtBearerEvents
//        {
//            OnAuthenticationFailed = context =>
//            {
//                Log.Error($"Autentisering feilet: {context.Exception.Message}");
//                return Task.CompletedTask;
//            },
//            OnTokenValidated = context =>
//            {
//              Log.Information("Token ble suksessfullt validert!");
//                return Task.CompletedTask;
//            },
//            OnForbidden = context =>
//            {
//                Log.Error("Tilgang nektet (Forbidden) - sjekk scopes/policies.");
//                return Task.CompletedTask;
//            }
//        };


//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            // Sørger for at vi stoler på signaturen fra Keycloak
//            SignatureValidator = delegate (string token, TokenValidationParameters parameters)
//            {
//                var jwt = new Microsoft.IdentityModel.JsonWebTokens.JsonWebToken(token);
//                return jwt;
//            }
//        };
//    });

// 2. Konfigurer Autorisasjon basert på Scopes
//builder.Services.AddAuthorization(options =>
//{
//    // Vi definerer en "Policy" som krever at scopet 'secret-api-scope' er tilstede
//    //options.AddPolicy("M2MPolicy", policy => 
//    //    policy.RequireClaim("scope", "secret-api-scope"));

//    options.AddPolicy("M2MPolicy", policy =>
//      policy.RequireAssertion(context =>
//          context.User.HasClaim(c =>
//              c.Type == "scope" && c.Value.Split(' ').Contains("secret-api-scope"))));
//});

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "M2M Resource Server WebApi");
    c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
});

app.UseHttpsRedirection();

app.UseAuthentication(); // Hvem er du?
app.UseAuthorization();  // Hva har du lov til?

app.MapControllers();

app.Run();