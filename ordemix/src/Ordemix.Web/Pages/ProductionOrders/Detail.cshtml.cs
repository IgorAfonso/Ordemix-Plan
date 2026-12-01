using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.ProductionExecution;
using Ordemix.Application.ProductionOrders;

namespace Ordemix.Web.Pages.ProductionOrders;

public sealed class DetailModel(ProductionOrderLinkService orders, ProductionExecutionLinkService execution) : PageModel
{
    public OrderDetailModel? Order { get; private set; }
    public string? Detail { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await orders.GetAsync(id, cancellationToken);
        if (!result.Succeeded)
            return NotFound();

        Order = result.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostUpdateAsync(Guid id, Guid itemId, decimal plannedQuantity, Guid? productionLineId, CancellationToken cancellationToken)
    {
        var result = await orders.UpdateAsync(id, new UpdateOrderCommand(itemId, plannedQuantity, productionLineId), cancellationToken);
        return await ShowAsync(id, result.Succeeded ? null : result.Detail, cancellationToken);
    }

    public async Task<IActionResult> OnPostReleaseAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await orders.ReleaseAsync(id, cancellationToken);
        return await ShowAsync(id, result.Succeeded ? null : result.Detail, cancellationToken);
    }

    public async Task<IActionResult> OnPostProducedAsync(Guid id, decimal producedQuantity, decimal expectedProducedQuantity, CancellationToken cancellationToken)
    {
        var result = await execution.ReportProducedAsync(id, new ProducedQuantityCommand(producedQuantity, expectedProducedQuantity), cancellationToken);
        return await ShowAsync(id, result.Succeeded ? null : result.Detail, cancellationToken);
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await execution.CompleteAsync(id, cancellationToken);
        return await ShowAsync(id, result.Succeeded ? null : result.Detail, cancellationToken);
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await execution.CancelAsync(id, cancellationToken);
        return await ShowAsync(id, result.Succeeded ? null : result.Detail, cancellationToken);
    }

    private async Task<IActionResult> ShowAsync(Guid id, string? detail, CancellationToken cancellationToken)
    {
        Detail = detail;
        Order = (await orders.GetAsync(id, cancellationToken)).Value;
        return Page();
    }
}
