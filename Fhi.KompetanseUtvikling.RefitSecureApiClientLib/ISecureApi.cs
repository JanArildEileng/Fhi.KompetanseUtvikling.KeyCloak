using Refit;

namespace Fhi.KompetanseUtvikling.RefitSecureApiClientLib;

public interface ISecureApi
{
    [Get("/SecureWeatherForecast")]
    Task<HttpResponseMessage> GetWeatherForecast();


    [Get("/Claims")]
    Task<HttpResponseMessage> GetClaims();


}
