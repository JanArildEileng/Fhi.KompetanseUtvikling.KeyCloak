using Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib;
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
 //   .Enrich.WithComputed("SourceContextName", "Substring(SourceContext, LastIndexOf(SourceContext, '.') + 1)")
    .CreateLogger();

Log.Information("OAUTH2SERVER_URL: " +Configuration["OAUTH2SERVER_URL"]);
Log.Information("RESOURCE_URL: " + Configuration["RESOURCE_URL"]);


builder.Logging.ClearProviders();
builder.Host.UseSerilog();


builder.AddServiceDefaults();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "M2M Client App", Version = "v1" });
});

//Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib
builder.Services.AddResourceClient(builder.Configuration);

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "M2M Client App WebApi");
    c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
});


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
