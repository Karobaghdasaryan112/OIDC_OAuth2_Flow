using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;

[Route("connect")]
public class AuthorizationController : Controller
{
    [HttpGet("authorize")]
    public IActionResult Authorize()
    {

        if (!User.Identity.IsAuthenticated)
        {
            var query = string.Join("&", Request.Query.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));
            var returnUrl = $"/connect/authorize?{query}";
            return LocalRedirect($"/Identity/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}");
        }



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
