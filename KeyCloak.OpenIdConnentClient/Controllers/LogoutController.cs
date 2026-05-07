using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace KeyCloak.OpenIdConnentClient.Controllers;

[ApiController]
[Route("[controller]")]
public class LogoutController : ControllerBase
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public LogoutController(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    [HttpGet(Name = "Logout")]
    public IActionResult Logout()
    {
        var callbackUrl = Url.Action(
            "LoggedOut",
            "Account",
            null,
            Request.Scheme);

        var idToken = User.FindFirst("id_token")?.Value;

        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = callbackUrl
            },
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }

}
