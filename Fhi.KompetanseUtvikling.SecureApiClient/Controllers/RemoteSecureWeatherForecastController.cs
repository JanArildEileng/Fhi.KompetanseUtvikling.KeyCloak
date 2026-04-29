using Fhi.KompetanseUtvikling.RefitSecureApiClientLib;
using Microsoft.AspNetCore.Mvc;

namespace KeyCloak.SecureApiClient.Controllers;

[ApiController]
[Route("[controller]")]
public class RemoteSecureWeatherForecastController : ControllerBase
{

    [HttpGet(Name = "GetSecureWeatherForecast")]
    public async Task<IEnumerable<WeatherForecast> > Get([FromServices] SecureWeatherClient secureWeatherClient)
    {

        return await secureWeatherClient.GetWeatherForecast();
    }
}
