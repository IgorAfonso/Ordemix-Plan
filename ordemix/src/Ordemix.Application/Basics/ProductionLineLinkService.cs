using Ordemix.Application.Common;
using Ordemix.Application.ProductionOrders;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Application.Basics;

public sealed class ProductionLineLinkService(
    IProductionLineRepository lines,
    IProductionResourceRepository resources,
    ICurrentUser currentUser,
    IProductionOrderRepository orders)
{
    public const int SearchLimit = 50;

    public async Task<OperationResult<ProductionLineModel>> CreateAsync(
        CreateProductionLineCommand command,
        CancellationToken cancellationToken)
    {
        var created = ProductionLine.Create(Guid.CreateVersion7(), currentUser.CompanyId, command.Code, command.Name);
        if (!created.Succeeded)
            return Refuse<ProductionLineModel>(created.Refusal!.Value);

        var line = created.Value!;
        if (await lines.CodeExistsAsync(line.CodeKey, null, cancellationToken))
            return Refuse<ProductionLineModel>(DomainRefusal.DuplicateLineCode);

        await lines.AddAsync(line, cancellationToken);
        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionLineModel>.Success(ToModel(line), "Linha cadastrada.");
    }

    public async Task<OperationResult<IReadOnlyList<ProductionLineModel>>> SearchAsync(string? term, CancellationToken cancellationToken)
    {
        var found = await lines.SearchAsync(term, SearchLimit, cancellationToken);
        IReadOnlyList<ProductionLineModel> visible = found
            .Where(line => line.CompanyId == currentUser.CompanyId)
            .Select(ToModel)
            .ToList();
        return OperationResult<IReadOnlyList<ProductionLineModel>>.Success(visible, "Linhas consultadas.");
    }

    public async Task<OperationResult<ProductionLineModel>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var line = await FindOwnedAsync(id, cancellationToken);
        if (line is null)
            return Refuse<ProductionLineModel>(DomainRefusal.NotFound);

        return OperationResult<ProductionLineModel>.Success(ToModel(line), "Linha consultada.");
    }

    public async Task<OperationResult<ProductionLineModel>> UpdateAsync(
        Guid id,
        UpdateProductionLineCommand command,
        CancellationToken cancellationToken)
    {
        var line = await FindOwnedAsync(id, cancellationToken);
        if (line is null)
            return Refuse<ProductionLineModel>(DomainRefusal.NotFound);
        if (line.RejectCodeChange(command.Code) is DomainRefusal codeRefusal)
            return Refuse<ProductionLineModel>(codeRefusal);

        var renamed = line.Rename(command.Name);
        if (!renamed.Succeeded)
            return Refuse<ProductionLineModel>(renamed.Refusal!.Value);

        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionLineModel>.Success(ToModel(line), "Linha atualizada.");
    }

    public async Task<OperationResult<ProductionLineModel>> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var line = await FindOwnedAsync(id, cancellationToken);
        if (line is null)
            return Refuse<ProductionLineModel>(DomainRefusal.NotFound);
        if (await orders.HasOpenOrderOnLineAsync(line.Id, cancellationToken))
            return Refuse<ProductionLineModel>(DomainRefusal.LineHasOpenOrder);

        line.Deactivate();
        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionLineModel>.Success(ToModel(line), "Linha inativada.");
    }

    public async Task<OperationResult<ProductionLineModel?>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var line = await FindOwnedAsync(id, cancellationToken);
        if (line is null)
            return Refuse<ProductionLineModel?>(DomainRefusal.NotFound);
        if (await orders.HasOpenOrderOnLineAsync(line.Id, cancellationToken)
            || await resources.AnyOnLineAsync(line.Id, cancellationToken))
            return Refuse<ProductionLineModel?>(DomainRefusal.InUse);

        await lines.DeleteAsync(line, cancellationToken);
        await lines.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionLineModel?>.Success(null, "Linha excluída.");
    }

    private async Task<ProductionLine?> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var line = await lines.FindAsync(id, cancellationToken);
        return line is null || line.CompanyId != currentUser.CompanyId ? null : line;
    }

    private static OperationResult<T> Refuse<T>(DomainRefusal refusal) =>
        OperationResult<T>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));

    private static ProductionLineModel ToModel(ProductionLine line) =>
        new(line.Id, line.Code, line.Name, line.IsActive);
}
