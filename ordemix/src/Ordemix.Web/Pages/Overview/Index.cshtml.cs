using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.Indicators;

namespace Ordemix.Web.Pages.Overview;

public sealed class IndexModel(ProductionOverviewLinkService overview) : PageModel
{
    public ProductionOverviewModel? Overview { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Overview = await overview.GetAsync(cancellationToken);
    }
}
