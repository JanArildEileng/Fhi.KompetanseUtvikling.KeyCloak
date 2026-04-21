using Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib;
using Microsoft.AspNetCore.Mvc;
using Refit;
using Microsoft.AspNetCore.Authorization;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.ResourceServer.Controllers;

[ApiController]
[Route("[controller]")]

public class WorldWeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    private static readonly string[] Locations =
    [
        "Bergen", "London", "New York", "Sydney", "Hong Kong"
    ];


    [Microsoft.AspNetCore.Authorization.Authorize("M2MPolicy")]
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Location = Locations[Random.Shared.Next(Locations.Length)],
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
}
