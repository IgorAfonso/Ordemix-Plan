using Ordemix.Application.Common;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Application.Basics;

public sealed class ItemLinkService(
    IItemRepository items,
    ICurrentUser currentUser,
    IItemUsageQuery usage,
    IManufacturedStructurePort structures)
{
    public const int SearchLimit = 50;

    public async Task<OperationResult<ItemModel>> CreateAsync(CreateItemCommand command, CancellationToken cancellationToken)
    {
        if (!TryParseType(command.Type, out var type))
            return Refuse<ItemModel>(DomainRefusal.MissingType);

        var created = Item.Create(
            Guid.CreateVersion7(),
            currentUser.CompanyId,
            command.Code,
            command.Name,
            type,
            command.UnitOfMeasure);
        if (!created.Succeeded)
            return Refuse<ItemModel>(created.Refusal!.Value);

        var item = created.Value!;
        if (await items.CodeExistsAsync(item.CodeKey, null, cancellationToken))
            return Refuse<ItemModel>(DomainRefusal.DuplicateItemCode);

        await items.AddAsync(item, cancellationToken);
        await items.SaveChangesAsync(cancellationToken);
        return OperationResult<ItemModel>.Success(ToModel(item), "Item cadastrado.");
    }

    public async Task<OperationResult<IReadOnlyList<ItemModel>>> SearchAsync(string? term, CancellationToken cancellationToken)
    {
        var found = await items.SearchAsync(term, SearchLimit, cancellationToken);
        IReadOnlyList<ItemModel> visible = found
            .Where(item => item.CompanyId == currentUser.CompanyId)
            .Select(ToModel)
            .ToList();
        return OperationResult<IReadOnlyList<ItemModel>>.Success(visible, "Itens consultados.");
    }

    public async Task<OperationResult<ItemModel>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await FindOwnedAsync(id, cancellationToken);
        if (item is null)
            return Refuse<ItemModel>(DomainRefusal.NotFound);

        return OperationResult<ItemModel>.Success(ToModel(item), "Item consultado.");
    }

    public async Task<OperationResult<ItemModel>> UpdateAsync(
        Guid id,
        UpdateItemCommand command,
        CancellationToken cancellationToken)
    {
        var item = await FindOwnedAsync(id, cancellationToken);
        if (item is null)
            return Refuse<ItemModel>(DomainRefusal.NotFound);

        if (item.RejectCodeChange(command.Code) is DomainRefusal codeRefusal)
            return Refuse<ItemModel>(codeRefusal);

        if (!TryParseType(command.Type, out var type))
            return Refuse<ItemModel>(DomainRefusal.MissingType);

        var previousType = item.Type;
        var changed = item.ChangeDetails(command.Name, type, command.UnitOfMeasure);
        if (!changed.Succeeded)
            return Refuse<ItemModel>(changed.Refusal!.Value);

        if (previousType == ItemType.ManufacturedProduct && type != ItemType.ManufacturedProduct)
            await structures.RemoveCurrentStructureAsync(item.Id, cancellationToken);

        await items.SaveChangesAsync(cancellationToken);
        return OperationResult<ItemModel>.Success(ToModel(item), "Item atualizado.");
    }

    public async Task<OperationResult<ItemModel>> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await FindOwnedAsync(id, cancellationToken);
        if (item is null)
            return Refuse<ItemModel>(DomainRefusal.NotFound);

        item.Deactivate();
        await items.SaveChangesAsync(cancellationToken);
        return OperationResult<ItemModel>.Success(ToModel(item), "Item inativado.");
    }

    public async Task<OperationResult<ItemModel?>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await FindOwnedAsync(id, cancellationToken);
        if (item is null)
            return Refuse<ItemModel?>(DomainRefusal.NotFound);

        if (await usage.IsReferencedByCurrentStructureOrOpenOrderAsync(item.Id, cancellationToken))
            return Refuse<ItemModel?>(DomainRefusal.InUse);

        await items.DeleteAsync(item, cancellationToken);
        await items.SaveChangesAsync(cancellationToken);
        return OperationResult<ItemModel?>.Success(null, "Item excluído.");
    }

    private async Task<Item?> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.FindAsync(id, cancellationToken);
        if (item is null || item.CompanyId != currentUser.CompanyId)
            return null;

        return item;
    }

    private static bool TryParseType(string? type, out ItemType parsed)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            parsed = default;
            return false;
        }

        return Enum.TryParse(type.Trim(), ignoreCase: false, out parsed) && Enum.IsDefined(parsed);
    }

    private static OperationResult<T> Refuse<T>(DomainRefusal refusal) =>
        OperationResult<T>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));

    private static ItemModel ToModel(Item item) => new(
        item.Id,
        item.Code,
        item.Name,
        item.Type.ToString(),
        item.UnitOfMeasure,
        item.IsActive);
}
