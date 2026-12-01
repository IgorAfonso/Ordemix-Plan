using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.Basics;

namespace Ordemix.Web.Controllers;

[Route("api/production-lines")]
public sealed class ProductionLinesController(ProductionLineLinkService lines) : OrdemixController
{
    public sealed record LineRequest(string? Code, string? Name);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LineRequest? request, CancellationToken cancellationToken)
    {
        var result = await lines.CreateAsync(new CreateProductionLineCommand(request?.Code, request?.Name), cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        return CreatedResource(result.Message, result.Value, $"/api/production-lines/{result.Value.Id}");
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? term, CancellationToken cancellationToken)
    {
        var result = await lines.SearchAsync(term, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await lines.GetAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] LineRequest? request, CancellationToken cancellationToken)
    {
        var result = await lines.UpdateAsync(id, new UpdateProductionLineCommand(request?.Code, request?.Name), cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await lines.DeactivateAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await lines.DeleteAsync(id, cancellationToken);
        return result.Succeeded ? Success(result.Message, result.Value) : MapFailure(result.StatusCode, result.Detail);
    }
}
