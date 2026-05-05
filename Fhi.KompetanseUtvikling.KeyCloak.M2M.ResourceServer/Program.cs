using Fhi.KompetanseUtvikling.AuthLib;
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

Log.Information("OAUTH2SERVER_URL: " + Configuration["OAUTH2SERVER_URL"]);

builder.Logging.ClearProviders();
builder.Host.UseSerilog();

builder.AddServiceDefaults();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "M2M Resource Server   ", Version = "v1" });
});

//AddAuthentication,AddAuthorization
builder.Services.AddJwtBearerAuthenticationSupport(Configuration);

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