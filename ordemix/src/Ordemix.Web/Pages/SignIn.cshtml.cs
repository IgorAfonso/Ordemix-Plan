using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.Identity;
using Ordemix.Web.Identity;

namespace Ordemix.Web.Pages;

[AllowAnonymous]
public sealed class SignInModel(AuthLinkService auth) : PageModel
{
    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? Password { get; set; }

    public string? Detail { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var result = await auth.SignInAsync(Email, Password, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            Detail = result.Detail;
            return Page();
        }

        await SessionCookie.SignInAsync(HttpContext, result.Value);
        return Redirect("/items");
    }
}
