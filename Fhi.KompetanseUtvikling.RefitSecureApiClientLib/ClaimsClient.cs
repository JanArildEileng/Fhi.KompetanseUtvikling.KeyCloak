using Microsoft.Extensions.Configuration;
using Refit;

namespace Fhi.KompetanseUtvikling.RefitSecureApiClientLib
{
    public class ClaimsClient
    {
        private readonly ISecureApi secureApi;

        public ClaimsClient(ISecureApi secureApi, IConfiguration configuration)
        {
            this.secureApi = secureApi;
        }

        public async Task<string> GetClaims()
        {
            try
            {
                var response = await secureApi.GetClaims();
                if (response.IsSuccessStatusCode)
                {
                    var claims = await response.Content.ReadAsStringAsync();
                    return claims;
                }
                throw new Exception("GetClaims failed " + response.ReasonPhrase);
            }
            catch (ApiException apiException)
            {
                throw;
            }
            catch (Exception exp)
            {
                throw;
            }

        }
    }
}
