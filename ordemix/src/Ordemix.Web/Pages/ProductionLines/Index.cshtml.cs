using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.Basics;

namespace Ordemix.Web.Pages.ProductionLines;

public sealed class IndexModel(ProductionLineLinkService lines, ProductionResourceLinkService resources) : PageModel
{
    public IReadOnlyList<ProductionLineModel> Lines { get; private set; } = [];
    public IReadOnlyList<ProductionResourceModel> Resources { get; private set; } = [];
    public string? Detail { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken) => await LoadAsync(cancellationToken);

    public async Task<IActionResult> OnPostLineAsync(string? code, string? name, CancellationToken cancellationToken)
    {
        var result = await lines.CreateAsync(new CreateProductionLineCommand(code, name), cancellationToken);
        Detail = result.Succeeded ? null : result.Detail;
        await LoadAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostResourceAsync(Guid productionLineId, string? code, string? name, CancellationToken cancellationToken)
    {
        var result = await resources.CreateAsync(new CreateProductionResourceCommand(productionLineId, code, name), cancellationToken);
        Detail = result.Succeeded ? null : result.Detail;
        await LoadAsync(cancellationToken);
        return Page();
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        Lines = (await lines.SearchAsync(null, cancellationToken)).Value ?? [];
        Resources = (await resources.SearchAsync(null, cancellationToken)).Value ?? [];
    }
}
