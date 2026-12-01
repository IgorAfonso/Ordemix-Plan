using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.Indicators;

namespace Ordemix.Web.Controllers;

[Route("api/production-overview")]
public sealed class ProductionOverviewController(ProductionOverviewLinkService overview) : OrdemixController
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await overview.GetAsync(cancellationToken);
        return Success("Indicadores consultados.", result);
    }
}
