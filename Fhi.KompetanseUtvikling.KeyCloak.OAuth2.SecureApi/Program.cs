using Serilog;
using KeyCloak.SecureApi;
using Fhi.KompetanseUtvikling.AuthLib;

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
    .CreateLogger();

Log.Information("OAUTH2SERVER_URL: " +Configuration["OAUTH2SERVER_URL"]);

builder.Services.AddControllers();

//AddAuthentication,AddAuthorization
builder.Services.AddJwtBearerAuthenticationSupport(Configuration);

//Swagger+KeyCloack
builder.Services.AddSwaggerGenOAuth2Support(Configuration);

var app = builder.Build();

app.MapDefaultEndpoints();


//Swagger+KeyCloack
app.UseSwaggerWithOAuth2Support(Configuration);


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();