var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "M2M Resource Server   ", Version = "v1" });
});


var app = builder.Build();

app.MapDefaultEndpoints();


app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "M2M Resource Server WebApi");
    c.RoutePrefix = string.Empty; // Set Swagger UI at apps root
});


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
