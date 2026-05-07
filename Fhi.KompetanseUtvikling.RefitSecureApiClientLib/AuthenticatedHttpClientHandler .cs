using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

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
            //legg til JWT token (fra Keycloak SwaggerUI Authorization) i Authorization header for alle utgående HTTP requests fra Refit-klienten

            /*
        var token = await _httpContextAccessor.HttpContext
            .GetTokenAsync("access_token");
            */

            var authHeader = _httpContextAccessor.HttpContext
                .Request.Headers["Authorization"]
                .ToString();

            var token = authHeader.StartsWith("Bearer ")
                ? authHeader.Substring("Bearer ".Length)
                : null;


            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
