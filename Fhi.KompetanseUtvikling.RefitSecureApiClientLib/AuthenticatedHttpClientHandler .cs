using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;


namespace Fhi.KompetanseUtvikling.RefitSecureApiClientLib
{
    public class AuthenticatedHttpClientHandler : DelegatingHandler
    {
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpContextAccessor;

        public AuthenticatedHttpClientHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
          {
            //enten hentes token direkte fra HttpContext (hvis det er lagret der av OpenIdConnect middleware) eller så hentes token fra Authorization header i innkommende request

            var token = (string?)null;
            try
            {
                   token = await _httpContextAccessor.HttpContext
                  .GetTokenAsync("access_token");
            }
            catch (Exception)
            {
            }
         

            if (token==null)
            {
                var authHeader = _httpContextAccessor.HttpContext
                    .Request.Headers["Authorization"]
                    .ToString();

                token = authHeader.StartsWith("Bearer ")
                ? authHeader.Substring("Bearer ".Length)
                : null;
            }

            //legg til JWT token i Authorization header for alle utgående HTTP requests fra Refit-klienten

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
