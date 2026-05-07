using Fhi.KompetanseUtvikling.RefitSecureApiClientLib;
using Microsoft.AspNetCore.Mvc;

namespace KeyCloak.SwaggerClient.Controllers;

[ApiController]
[Route("[controller]")]
public class RemoteSecureController : ControllerBase
{

    [HttpGet(Name = "GetSecureWeatherForecast")]
    public async Task<IEnumerable<WeatherForecast> > Get([FromServices] SecureWeatherClient secureWeatherClient)
    {
        return await secureWeatherClient.GetWeatherForecast();
    }

    [HttpGet("Claims",Name = "GetClaims")]
    public async Task<string> Get([FromServices] ClaimsClient claimsClient)
    {

        return await claimsClient.GetClaims();
    }

}
