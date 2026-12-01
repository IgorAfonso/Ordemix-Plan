using Microsoft.AspNetCore.Mvc;
using Ordemix.Application.Basics;

namespace Ordemix.Web.Controllers;

[Route("api/items")]
public sealed class ItemsController(ItemLinkService items) : OrdemixController
{
    public sealed record ItemRequest(string? Code, string? Name, string? Type, string? UnitOfMeasure);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ItemRequest? request, CancellationToken cancellationToken)
    {
        var result = await items.CreateAsync(ToCreate(request), cancellationToken);
        if (!result.Succeeded || result.Value is null)
            return MapFailure(result.StatusCode, result.Detail);

        return CreatedResource(result.Message, result.Value, $"/api/items/{result.Value.Id}");
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? term, CancellationToken cancellationToken)
    {
        var result = await items.SearchAsync(term, cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await items.GetAsync(id, cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ItemRequest? request, CancellationToken cancellationToken)
    {
        var result = await items.UpdateAsync(id, ToUpdate(request), cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await items.DeactivateAsync(id, cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await items.DeleteAsync(id, cancellationToken);
        if (!result.Succeeded)
            return MapFailure(result.StatusCode, result.Detail);

        return Success(result.Message, result.Value);
    }

    private static CreateItemCommand ToCreate(ItemRequest? request) =>
        new(request?.Code, request?.Name, request?.Type, request?.UnitOfMeasure);

    private static UpdateItemCommand ToUpdate(ItemRequest? request) =>
        new(request?.Code, request?.Name, request?.Type, request?.UnitOfMeasure);
}
