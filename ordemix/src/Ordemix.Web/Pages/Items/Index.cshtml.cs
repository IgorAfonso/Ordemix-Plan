using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Ordemix.Application.Basics;

namespace Ordemix.Web.Pages.Items;

public sealed class IndexModel(ItemLinkService items) : PageModel
{
    public static IReadOnlyList<ItemTypeOption> TypeOptions { get; } =
    [
        new("ManufacturedProduct", "Produto fabricado"),
        new("Component", "Componente"),
        new("RawMaterial", "Matéria-prima")
    ];

    public IReadOnlyList<ItemModel> Items { get; private set; } = [];

    public string? Term { get; private set; }

    public string? Detail { get; private set; }

    public async Task OnGetAsync(string? term, CancellationToken cancellationToken)
    {
        Term = term;
        await LoadAsync(term, cancellationToken);
    }

    public async Task<IActionResult> OnPostCreateAsync(
        string? code,
        string? name,
        string? type,
        string? unitOfMeasure,
        CancellationToken cancellationToken)
    {
        var result = await items.CreateAsync(new CreateItemCommand(code, name, type, unitOfMeasure), cancellationToken);
        if (!result.Succeeded)
        {
            Detail = result.Detail;
            await LoadAsync(null, cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync(
        Guid id,
        string? name,
        string? type,
        string? unitOfMeasure,
        CancellationToken cancellationToken)
    {
        var result = await items.UpdateAsync(id, new UpdateItemCommand(null, name, type, unitOfMeasure), cancellationToken);
        if (!result.Succeeded)
        {
            Detail = result.Detail;
            await LoadAsync(null, cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await items.DeactivateAsync(id, cancellationToken);
        if (!result.Succeeded)
        {
            Detail = result.Detail;
            await LoadAsync(null, cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    private async Task LoadAsync(string? term, CancellationToken cancellationToken)
    {
        var result = await items.SearchAsync(term, cancellationToken);
        Items = result.Value ?? [];
    }

    public sealed record ItemTypeOption(string Value, string Label);
}
