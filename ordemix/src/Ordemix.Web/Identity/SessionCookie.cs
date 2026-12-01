using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Ordemix.Application.Identity;
using Ordemix.Infrastructure.Identity;

namespace Ordemix.Web.Identity;

public static class SessionCookie
{
    public static Task SignInAsync(HttpContext httpContext, SessionModel session)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, session.UserId.ToString()),
            new(ClaimTypes.Name, session.Name),
            new(HttpCurrentUser.CompanyClaim, session.CompanyId.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }
}
