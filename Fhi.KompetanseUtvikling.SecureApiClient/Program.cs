using Fhi.KompetanseUtvikling.AuthLib;
using Fhi.KompetanseUtvikling.RefitSecureApiClientLib;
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

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new() { Title = "SecureApi Client", Version = "v1" });
//});

builder.Services.AddSecureApiClient(builder.Configuration);


//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultScheme = "Cookies";
//    options.DefaultChallengeScheme = "oidc";
//})
//.AddCookie("Cookies")
//.AddOpenIdConnect("oidc", options =>
//{
////    options.Authority = "https://<keycloak>/realms/myrealm";
//    options.Authority = Configuration["OAUTH2SERVER_URL"] + "/realms/KompetanseUtvikling";
//    options.ClientId = "TestSecureApiClient";
//   // options.ClientSecret = "2KzQlMVv4v4GXSmCI4Cz5Ha8zuGRXwkA"; // hvis confidential
//    options.ResponseType = "code";

//      options.RequireHttpsMetadata = false;  //kun test

//    options.SaveTokens = true;

//    options.Scope.Add("openid");
//    options.Scope.Add("profile");

// //   options.CallbackPath = "/signin-oidc";

//});


//AddAuthentication,AddAuthorization
//builder.Services.AddJwtBearerAuthenticationSupport(Configuration);


//Swagger+KeyCloack
builder.Services.AddSwaggerGenOAuth2Support(Configuration);

var app = builder.Build();

app.MapDefaultEndpoints();

//Swagger+KeyCloack
app.UseSwaggerWithOAuth2Support(Configuration);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//app.UseAuthentication();
//app.UseAuthorization();

app.MapControllers();

app.Run();
