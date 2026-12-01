using Ordemix.Application.Common;
using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Application.Basics;

public sealed class ProductionResourceLinkService(
    IProductionResourceRepository resources,
    IProductionLineRepository lines,
    ICurrentUser currentUser)
{
    public const int SearchLimit = 50;

    public async Task<OperationResult<ProductionResourceModel>> CreateAsync(
        CreateProductionResourceCommand command,
        CancellationToken cancellationToken)
    {
        if (await ActiveLineAsync(command.ProductionLineId, cancellationToken) is null)
            return Refuse<ProductionResourceModel>(DomainRefusal.ResourceLineInactive);

        var created = ProductionResource.Create(
            Guid.CreateVersion7(),
            currentUser.CompanyId,
            command.ProductionLineId,
            command.Code,
            command.Name);
        if (!created.Succeeded)
            return Refuse<ProductionResourceModel>(created.Refusal!.Value);

        var resource = created.Value!;
        if (await resources.CodeExistsAsync(resource.CodeKey, null, cancellationToken))
            return Refuse<ProductionResourceModel>(DomainRefusal.DuplicateResourceCode);

        await resources.AddAsync(resource, cancellationToken);
        await resources.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionResourceModel>.Success(ToModel(resource), "Recurso cadastrado.");
    }

    public async Task<OperationResult<IReadOnlyList<ProductionResourceModel>>> SearchAsync(
        string? term,
        CancellationToken cancellationToken)
    {
        var found = await resources.SearchAsync(term, SearchLimit, cancellationToken);
        IReadOnlyList<ProductionResourceModel> visible = found
            .Where(resource => resource.CompanyId == currentUser.CompanyId)
            .Select(ToModel)
            .ToList();
        return OperationResult<IReadOnlyList<ProductionResourceModel>>.Success(visible, "Recursos consultados.");
    }

    public async Task<OperationResult<ProductionResourceModel>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var resource = await FindOwnedAsync(id, cancellationToken);
        if (resource is null)
            return Refuse<ProductionResourceModel>(DomainRefusal.NotFound);

        return OperationResult<ProductionResourceModel>.Success(ToModel(resource), "Recurso consultado.");
    }

    public async Task<OperationResult<ProductionResourceModel>> UpdateAsync(
        Guid id,
        UpdateProductionResourceCommand command,
        CancellationToken cancellationToken)
    {
        var resource = await FindOwnedAsync(id, cancellationToken);
        if (resource is null)
            return Refuse<ProductionResourceModel>(DomainRefusal.NotFound);
        if (resource.RejectCodeChange(command.Code) is DomainRefusal codeRefusal)
            return Refuse<ProductionResourceModel>(codeRefusal);
        if (await ActiveLineAsync(command.ProductionLineId, cancellationToken) is null)
            return Refuse<ProductionResourceModel>(DomainRefusal.ResourceLineInactive);

        var moved = resource.Move(command.ProductionLineId, command.Name);
        if (!moved.Succeeded)
            return Refuse<ProductionResourceModel>(moved.Refusal!.Value);

        await resources.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionResourceModel>.Success(ToModel(resource), "Recurso atualizado.");
    }

    public async Task<OperationResult<ProductionResourceModel>> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var resource = await FindOwnedAsync(id, cancellationToken);
        if (resource is null)
            return Refuse<ProductionResourceModel>(DomainRefusal.NotFound);

        resource.Deactivate();
        await resources.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionResourceModel>.Success(ToModel(resource), "Recurso inativado.");
    }

    public async Task<OperationResult<ProductionResourceModel?>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var resource = await FindOwnedAsync(id, cancellationToken);
        if (resource is null)
            return Refuse<ProductionResourceModel?>(DomainRefusal.NotFound);

        await resources.DeleteAsync(resource, cancellationToken);
        await resources.SaveChangesAsync(cancellationToken);
        return OperationResult<ProductionResourceModel?>.Success(null, "Recurso excluído.");
    }

    private async Task<ProductionLine?> ActiveLineAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var line = await lines.FindAsync(lineId, cancellationToken);
        if (line is null || line.CompanyId != currentUser.CompanyId || !line.IsActive)
            return null;

        return line;
    }

    private async Task<ProductionResource?> FindOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var resource = await resources.FindAsync(id, cancellationToken);
        return resource is null || resource.CompanyId != currentUser.CompanyId ? null : resource;
    }

    private static OperationResult<T> Refuse<T>(DomainRefusal refusal) =>
        OperationResult<T>.Failure(RefusalMessages.For(refusal), RefusalMessages.StatusCode(refusal));

    private static ProductionResourceModel ToModel(ProductionResource resource) =>
        new(resource.Id, resource.ProductionLineId, resource.Code, resource.Name, resource.IsActive);
}
