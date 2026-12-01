using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.ProductEngineering;

namespace Ordemix.Web.Controllers;

[Route("api/items/{itemId:guid}/structure")]
public sealed class ProductStructuresController(ProductStructureLinkService structures) : OrdemixController
{
    public sealed record AddLineRequest(Guid ComponentItemId, decimal Quantity);

    public sealed record QuantityRequest(decimal Quantity);

    [HttpGet]
    public async Task<IActionResult> Get(Guid itemId, CancellationToken cancellationToken)
    {
        var result = await structures.GetAsync(itemId, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("lines")]
    public async Task<IActionResult> Add(Guid itemId, [FromBody] AddLineRequest? request, CancellationToken cancellationToken)
    {
        var result = await structures.AddAsync(itemId, request?.ComponentItemId ?? Guid.Empty, request?.Quantity ?? 0, cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        return CreatedResource(result.Message, result.Value, $"/api/items/{itemId}/structure");
    }

    [HttpPatch("lines/{componentItemId:guid}")]
    public async Task<IActionResult> ChangeQuantity(
        Guid itemId,
        Guid componentItemId,
        [FromBody] QuantityRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await structures.ChangeQuantityAsync(itemId, componentItemId, request?.Quantity ?? 0, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpDelete("lines/{componentItemId:guid}")]
    public async Task<IActionResult> Remove(Guid itemId, Guid componentItemId, CancellationToken cancellationToken)
    {
        var result = await structures.RemoveAsync(itemId, componentItemId, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }
}
