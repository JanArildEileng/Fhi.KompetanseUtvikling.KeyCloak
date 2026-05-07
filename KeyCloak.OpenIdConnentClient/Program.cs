using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var Configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", false, true)
    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", true)
    .AddEnvironmentVariables()
    .Build();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

Log.Information("OAUTH2SERVER_URL: " +Configuration["OAUTH2SERVER_URL"]);

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "KeyCloak.OpenIdConnentClient", Version = "v1" });
});

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;      
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme,options =>
{
    options.Cookie.Name = "KeyCloak.OpenIdConnentClient.Cookie";
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
})
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{   
    options.Authority =  Configuration["OAUTH2SERVER_URL"] + Configuration["OpenIdConnecAuthenticationSupport:Authority"];// "/realms/KompetanseUtvikling";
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
        OnTokenResponseReceived = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Token response received. Access token: {AccessToken}", context.TokenEndpointResponse.AccessToken);
            logger.LogInformation("Token response received. Refresh token: {RefreshToken}", context.TokenEndpointResponse.RefreshToken);
            var allClaims = string.Join(", ", context.TokenEndpointResponse.Parameters.Select(p => $"{p.Key}: {p.Value}"));
            logger.LogInformation("Token response received. All claims: {AllClaims} : {time}", allClaims, DateTime.Now);
            return Task.CompletedTask;
        }
    };

});
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "KeyCloak.OpenIdConnentClient");
    c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();