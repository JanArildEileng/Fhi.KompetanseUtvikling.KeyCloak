using Microsoft.Extensions.Configuration;
using Refit;
using System.Net.Http.Json;

namespace Fhi.KompetanseUtvikling.RefitSecureApiClientLib
{
     public class SecureWeatherClient
    {
        private readonly ISecureApi secureApi;
        private string System;
        private string Miljo;

        public SecureWeatherClient(ISecureApi secureApi,IConfiguration configuration)
        {
            this.secureApi = secureApi;
            System = configuration["ResourceClient:System"]!;
            Miljo  = configuration["ResourceClient:Miljo"]!;
 //           Log.Information("InnsynLoggClient:"+System+"/"+Miljo);
        }

        public async Task<IEnumerable<WeatherForecast> > GetWeatherForecast()
        {
          
            try
            {
                var response = await secureApi.GetWeatherForecast();
                if (response.IsSuccessStatusCode)
                {
                    var weatherForecast = await response.Content.ReadFromJsonAsync<IEnumerable<WeatherForecast> >();
                    return weatherForecast;
                }
                throw new Exception("GetWeatherForecast failed " + response.ReasonPhrase);
            }
            catch (ApiException apiException)
            {
    //            Log.Error(apiException,"PostInnsynLogg "+apiException.Message);
                throw;
            }
            catch (Exception exp)
            {
      //          Log.Error(exp,"PostInnsynLogg "+exp.Message);
                throw;
            }

        }  
       
    }
}
