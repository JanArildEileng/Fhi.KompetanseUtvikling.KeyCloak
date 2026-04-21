using Refit;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib;

public interface IResourceApi
{
    [Get("/WorldWeatherForecast")]
    Task<HttpResponseMessage> GetWeatherForecast();

}
