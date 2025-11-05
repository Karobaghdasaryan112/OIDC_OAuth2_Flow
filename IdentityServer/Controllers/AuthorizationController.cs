using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

[Route("connect")]
public class AuthorizationController : Controller
{
    [Authorize]
    [HttpGet("authorize")]
    public IActionResult Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest();
        if (request == null)
        {
            return BadRequest("Invalid request");
        }

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                authenticationType: TokenValidationParameters.DefaultAuthenticationType,
                nameType: Claims.Name,
                roleType: Claims.Role));

        principal.SetClaim(Claims.Subject, User.Identity.Name ?? "unknown");
        principal.SetScopes(request.GetScopes());
        request.GetResources().ToList().ForEach(resource => principal.SetResources(resource));

        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }
}
