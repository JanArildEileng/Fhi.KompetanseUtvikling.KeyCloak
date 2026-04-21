using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Serilog;

public class ClientCredentialsFlowAuthHeaderHandler : DelegatingHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private string OAUTH2SERVER_URL;
    private string OpenidConnectTokenUrl;
    Dictionary<string, string> ClientCredentialsFlowParameters;
    private static string? _cachedToken;
    private static DateTime _tokenExpiry = DateTime.MinValue;

    public ClientCredentialsFlowAuthHeaderHandler(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;

        OAUTH2SERVER_URL = configuration["OAUTH2SERVER_URL"]!;
        OpenidConnectTokenUrl = OAUTH2SERVER_URL + configuration["OAuth2M2MClientSupport:Openid_connect_token_Url"]!;

        // Parametere for Client Credentials Flow
        ClientCredentialsFlowParameters = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", configuration["OAuth2M2MClientSupport:Client_id"]! },
            { "client_secret", configuration["OAuth2M2MClientSupport:Client_secret"]!},
            { "scope", configuration["OAuth2M2MClientSupport:Scope"]! }
        };
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
       // var token = await GetTokenAsync();

        if (string.IsNullOrEmpty(_cachedToken) )
            Log.Information("Get First Access Token");

        // Sjekk om vi må hente nytt (vi legger inn 30 sekunder margin)
        if (string.IsNullOrEmpty(_cachedToken) || DateTime.UtcNow >= _tokenExpiry.AddSeconds(-30))
        {
            await RefreshTokenAsync();
        } else
            Log.Information("Reusing cached Access Token (Expiry:"+_tokenExpiry.ToLocalTime()+")");
      
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _cachedToken);
        return await base.SendAsync(request, cancellationToken);
    }

    private async Task RefreshTokenAsync()
    {
         var client = _httpClientFactory.CreateClient();
        var requestContent = new FormUrlEncodedContent(ClientCredentialsFlowParameters);

        var response = await client.PostAsync(
            OpenidConnectTokenUrl,
            requestContent);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();
        _cachedToken = result!.access_token;

        // --- HER DEKODER VI TOKENET ---
        var handler = new JsonWebTokenHandler();
        var jwt = handler.ReadJsonWebToken(_cachedToken);
        
        // Henter 'exp' (expiration) fra tokenet og konverterer til UTC DateTime
       _tokenExpiry = jwt.ValidTo;
        
         Log.Information($"Nytt token hentet. Utløper kl: {_tokenExpiry.ToLocalTime()}");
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

        // Serilog vil nå formatere dette som strukturert JSON i loggen
        Log.Information("Mottok token: {@JwtDetails}", loggableObject);


    }

    /* //Uten caching av AccessToken 
    private async Task<string> GetTokenAsync()
    {
        var client = _httpClientFactory.CreateClient();
        var requestContent = new FormUrlEncodedContent(ClientCredentialsFlowParameters);

        var response = await client.PostAsync(
            OpenidConnectTokenUrl,
            requestContent);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();
        return result!.access_token;

    }
    */
}

// Enkel record for å mappe JSON-svaret
public record KeycloakTokenResponse(string access_token);