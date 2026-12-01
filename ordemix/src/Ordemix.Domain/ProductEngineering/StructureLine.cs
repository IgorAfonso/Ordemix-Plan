using Ordemix.Domain.Common;

namespace Ordemix.Domain.ProductEngineering;

public sealed class StructureLine
{
    private StructureLine()
    {
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid ParentItemId { get; private set; }
    public Guid ComponentItemId { get; private set; }
    public Quantity Quantity { get; private set; }

    public static DomainResult<StructureLine> Create(
        Guid id,
        Guid companyId,
        Guid parentItemId,
        Guid componentItemId,
        decimal quantity)
    {
        var parsed = Quantity.CreatePositive(quantity);
        if (!parsed.Succeeded)
            return DomainResult<StructureLine>.Refuse(parsed.Refusal!.Value);

        return DomainResult<StructureLine>.Ok(new StructureLine
        {
            Id = id,
            CompanyId = companyId,
            ParentItemId = parentItemId,
            ComponentItemId = componentItemId,
            Quantity = parsed.Value
        });
    }

    public DomainRefusal? ChangeQuantity(decimal quantity)
    {
        var parsed = Quantity.CreatePositive(quantity);
        if (!parsed.Succeeded)
            return parsed.Refusal;

        Quantity = parsed.Value;
        return null;
    }
}
