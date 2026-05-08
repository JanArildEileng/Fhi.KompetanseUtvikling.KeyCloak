using Refit;

namespace SecureApi.RefitClientLib;

public interface ISecureApi
{
    [Get("/SecureWeatherForecast")]
    Task<HttpResponseMessage> GetWeatherForecast();


    [Get("/Claims")]
    Task<HttpResponseMessage> GetClaims();


}
