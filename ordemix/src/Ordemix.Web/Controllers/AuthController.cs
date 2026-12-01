using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.Identity;
using Ordemix.Web.Identity;

namespace Ordemix.Web.Controllers;

[Route("api/auth")]
public sealed class AuthController(AuthLinkService auth) : OrdemixController
{
    public sealed record SignInRequest(string? Email, string? Password);

    [AllowAnonymous]
    [HttpPost("sign-in")]
    public async Task<IActionResult> SignIn([FromBody] SignInRequest? request, CancellationToken cancellationToken)
    {
        var result = await auth.SignInAsync(request?.Email, request?.Password, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        await SessionCookie.SignInAsync(HttpContext, result.Value);
        return Success(result.Message, result.Value);
    }

    [HttpPost("sign-out")]
    public async Task<IActionResult> EndSession()
    {
        var result = auth.SignOut();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Success(result.Message, result.Value);
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var result = await auth.MeAsync(cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }
}
