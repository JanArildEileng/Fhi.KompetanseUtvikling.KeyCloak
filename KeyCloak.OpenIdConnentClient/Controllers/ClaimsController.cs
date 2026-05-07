using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace KeyCloak.OpenIdConnentClient.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public ClaimsController(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    [Authorize]
    [HttpGet(Name = "GetClaims")]
    public async Task<IActionResult> GetClaims()
    {
        var token = await httpContextAccessor.HttpContext
           .GetTokenAsync("access_token");

        if (token != null)
        {

            var handler = new JsonWebTokenHandler();
            var jwt = handler.ReadJsonWebToken(token);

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

            return Ok(loggableObject);
        }
        return Unauthorized();
    }



}
