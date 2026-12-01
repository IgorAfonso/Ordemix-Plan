using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.ProductionOrders;

namespace Ordemix.Web.Pages.ProductionOrders;

public sealed class IndexModel(ProductionOrderLinkService orders) : PageModel
{
    public IReadOnlyList<OrderSummaryModel> Orders { get; private set; } = [];
    public string? Term { get; private set; }
    public string? Detail { get; private set; }

    public async Task OnGetAsync(string? term, CancellationToken cancellationToken)
    {
        Term = term;
        var result = await orders.SearchAsync(term, cancellationToken);
        Orders = result.Value ?? [];
        Detail = result.Succeeded ? null : result.Detail;
    }

    public async Task<IActionResult> OnPostCreateAsync(
        Guid itemId,
        decimal plannedQuantity,
        Guid? productionLineId,
        CancellationToken cancellationToken)
    {
        var result = await orders.CreateAsync(new CreateOrderCommand(itemId, plannedQuantity, productionLineId), cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            Detail = result.Detail;
            Orders = (await orders.SearchAsync(null, cancellationToken)).Value ?? [];
            return Page();
        }

        return Redirect($"/production-orders/{result.Value.Id}");
    }
}
