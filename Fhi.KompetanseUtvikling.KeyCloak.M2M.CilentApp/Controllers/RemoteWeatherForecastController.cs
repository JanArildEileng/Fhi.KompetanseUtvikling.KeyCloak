using Microsoft.AspNetCore.Mvc;
using ResourceServer.RefitClientLib;

namespace KeyCloak.M2M.ClientApp.Controllers;

[ApiController]
[Route("[controller]")]
public class RemoteWeatherForecastController : ControllerBase
{
    [HttpGet(Name = "GetRemoteWeatherForecast")]
    public async Task<IEnumerable<WeatherForecast> > Get([FromServices] ResourceClient resourceClient)
    {

        return await resourceClient.GetWeatherForecast();
    }
}
