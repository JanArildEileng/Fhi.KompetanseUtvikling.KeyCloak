using Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib;
using Microsoft.AspNetCore.Mvc;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.CilentApp.Controllers;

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
