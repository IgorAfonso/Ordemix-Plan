using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Ordemix.Application.Common;

namespace Ordemix.Infrastructure.Identity;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string CompanyClaim = "company_id";

    public Guid UserId => Read(ClaimTypes.NameIdentifier);

    public Guid CompanyId => Read(CompanyClaim);

    private Guid Read(string claimType)
    {
        var value = accessor.HttpContext?.User.FindFirst(claimType)?.Value;
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
