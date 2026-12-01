using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.ProductEngineering;

namespace Ordemix.Web.Pages.Items;

public sealed class StructureModel(ProductStructureLinkService structures) : PageModel
{
    public StructureNodeModel? Root { get; private set; }
    public string? Detail { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await structures.GetAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            Detail = result.Detail;
            return Page();
        }

        Root = result.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync(Guid id, Guid componentItemId, decimal quantity, CancellationToken cancellationToken)
    {
        var result = await structures.AddAsync(id, componentItemId, quantity, cancellationToken);
        Detail = result.Succeeded ? null : result.Detail;
        Root = result.Value ?? (await structures.GetAsync(id, cancellationToken)).Value;
        return Page();
    }

    public async Task<IActionResult> OnPostQuantityAsync(Guid id, Guid componentItemId, decimal quantity, CancellationToken cancellationToken)
    {
        var result = await structures.ChangeQuantityAsync(id, componentItemId, quantity, cancellationToken);
        Detail = result.Succeeded ? null : result.Detail;
        Root = result.Value ?? (await structures.GetAsync(id, cancellationToken)).Value;
        return Page();
    }

    public async Task<IActionResult> OnPostRemoveAsync(Guid id, Guid componentItemId, CancellationToken cancellationToken)
    {
        var result = await structures.RemoveAsync(id, componentItemId, cancellationToken);
        Detail = result.Succeeded ? null : result.Detail;
        Root = (await structures.GetAsync(id, cancellationToken)).Value;
        return Page();
    }
}
