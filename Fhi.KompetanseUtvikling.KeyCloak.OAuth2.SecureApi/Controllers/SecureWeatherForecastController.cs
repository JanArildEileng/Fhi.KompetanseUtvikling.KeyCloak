using Fhi.KompetanseUtvikling.RefitSecureApiClientLib;
using KeyCloak.SecureApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Serilog;

namespace KeyCloak.SecureApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SecureWeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];


       private static readonly string[] Locations =
    [
        "Geilo", "Ipswich", "Dallas", "Alices Spings", "Taiwan"
    ];


    [Authorize]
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


    [Authorize]
    [HttpGet("Access",Name = "GetAccessToken")]
    public IActionResult GetAccessToken()
    {
       var authHeader = Request.Headers["Authorization"].ToString();

        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();
            //    return Ok(token);

            var handler = new JsonWebTokenHandler();
            var jwt = handler.ReadJsonWebToken(token);

            // Henter 'exp' (expiration) fra tokenet og konverterer til UTC DateTime


            //  Log.Information($"Nytt token hentet. Utløper kl: {token.ToLocalTime()}");
            //   Log.Information(jwt.EncodedToken);

            var loggableObject = new
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audiences,
                //Claims = jwt.Claims.ToDictionary(c => c.Type, c => c.Value),
                Claims = jwt.Claims
                .GroupBy(c => c.Type)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => c.Value).ToArray()
                    ),
                Expires = jwt.ValidTo
            };

            return Ok(loggableObject);
            }
             return Unauthorized();
    }

}
