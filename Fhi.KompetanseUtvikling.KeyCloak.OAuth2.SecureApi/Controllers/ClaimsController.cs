using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace KeyCloak.SecureApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ClaimsController : ControllerBase
{

    [Authorize]
    [HttpGet(Name = "GetClaims")]
    public IActionResult GetClaims()
    {
       var authHeader = Request.Headers["Authorization"].ToString();

        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();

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
