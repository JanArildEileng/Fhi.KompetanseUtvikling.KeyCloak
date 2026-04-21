using Microsoft.Extensions.Configuration;
using Refit;
using System.Net.Http.Json;
using System.Text.Json;

namespace Fhi.KompetanseUtvikling.KeyCloak.M2M.RefitClientLib
{
   
     public class ResourceClient
    {
        private readonly IResourceApi resourceApi;
        private string System;
        private string Miljo;

        public ResourceClient(IResourceApi resourceApi,IConfiguration configuration)
        {
            this.resourceApi = resourceApi;
            System = configuration["ResourceClient:System"]!;
            Miljo  = configuration["ResourceClient:Miljo"]!;
 //           Log.Information("InnsynLoggClient:"+System+"/"+Miljo);
        }

        public async Task<IEnumerable<WeatherForecast> > GetWeatherForecast()
        {
          
            try
            {
                var response = await resourceApi.GetWeatherForecast();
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
