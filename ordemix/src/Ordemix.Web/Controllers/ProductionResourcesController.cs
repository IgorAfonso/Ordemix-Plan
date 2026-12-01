using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.Basics;

namespace Ordemix.Web.Controllers;

[Route("api/production-resources")]
public sealed class ProductionResourcesController(ProductionResourceLinkService resources) : OrdemixController
{
    public sealed record ResourceRequest(Guid ProductionLineId, string? Code, string? Name);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ResourceRequest? request, CancellationToken cancellationToken)
    {
        var result = await resources.CreateAsync(
            new CreateProductionResourceCommand(request?.ProductionLineId ?? Guid.Empty, request?.Code, request?.Name),
            cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        return CreatedResource(result.Message, result.Value, $"/api/production-resources/{result.Value.Id}");
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? term, CancellationToken cancellationToken)
    {
        var result = await resources.SearchAsync(term, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await resources.GetAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ResourceRequest? request, CancellationToken cancellationToken)
    {
        var result = await resources.UpdateAsync(
            id,
            new UpdateProductionResourceCommand(request?.ProductionLineId ?? Guid.Empty, request?.Code, request?.Name),
            cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await resources.DeactivateAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await resources.DeleteAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }
}
