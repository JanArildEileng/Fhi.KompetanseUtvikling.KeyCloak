using Refit;

namespace ResourceServer.RefitClientLib;

public interface IResourceApi
{
    [Get("/WorldWeatherForecast")]
    Task<HttpResponseMessage> GetWeatherForecast();

}
