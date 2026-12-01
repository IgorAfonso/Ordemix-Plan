using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.ProductionExecution;
using Ordemix.Application.ProductionOrders;

namespace Ordemix.Web.Controllers;

[Route("api/production-orders")]
public sealed class ProductionOrdersController(
    ProductionOrderLinkService orders,
    ProductionExecutionLinkService execution) : OrdemixController
{
    public sealed record OrderRequest(Guid ItemId, decimal PlannedQuantity, Guid? ProductionLineId);

    public sealed record ProducedRequest(decimal ProducedQuantity, decimal ExpectedProducedQuantity);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderRequest? request, CancellationToken cancellationToken)
    {
        var result = await orders.CreateAsync(
            new CreateOrderCommand(request?.ItemId ?? Guid.Empty, request?.PlannedQuantity ?? 0, request?.ProductionLineId),
            cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        return CreatedResource(result.Message, result.Value, $"/api/production-orders/{result.Value.Id}");
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? term, CancellationToken cancellationToken)
    {
        var result = await orders.SearchAsync(term, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await orders.GetAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrderRequest? request, CancellationToken cancellationToken)
    {
        var result = await orders.UpdateAsync(
            id,
            new UpdateOrderCommand(request?.ItemId ?? Guid.Empty, request?.PlannedQuantity ?? 0, request?.ProductionLineId),
            cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/release")]
    public async Task<IActionResult> Release(Guid id, CancellationToken cancellationToken)
    {
        var result = await orders.ReleaseAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/produced-quantity")]
    public async Task<IActionResult> Produced(Guid id, [FromBody] ProducedRequest? request, CancellationToken cancellationToken)
    {
        var result = await execution.ReportProducedAsync(
            id,
            new ProducedQuantityCommand(request?.ProducedQuantity ?? 0, request?.ExpectedProducedQuantity ?? 0),
            cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        var result = await execution.CompleteAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await execution.CancelAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }
}
