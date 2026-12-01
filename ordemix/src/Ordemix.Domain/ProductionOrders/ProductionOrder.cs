using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Domain.ProductionOrders;

public sealed class ProductionOrder
{
    private ProductionOrder()
    {
        Code = "";
        ProductCode = "";
        ProductName = "";
        ProductUnit = "";
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public string Code { get; private set; }
    public Guid ItemId { get; private set; }
    public string ProductCode { get; private set; }
    public string ProductName { get; private set; }
    public ItemType ProductType { get; private set; }
    public string ProductUnit { get; private set; }
    public Guid? ProductionLineId { get; private set; }
    public string? LineCode { get; private set; }
    public string? LineName { get; private set; }
    public Quantity PlannedQuantity { get; private set; }
    public Quantity ProducedQuantity { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public decimal Difference => ProducedQuantity.Value - PlannedQuantity.Value;

    public static DomainResult<ProductionOrder> OpenDraft(
        Guid id,
        Guid companyId,
        Guid itemId,
        string productCode,
        string productName,
        ItemType productType,
        string productUnit,
        decimal plannedQuantity,
        Guid? productionLineId,
        string? lineCode,
        string? lineName,
        DateTime createdAtUtc)
    {
        var planned = Quantity.CreatePositive(plannedQuantity);
        if (!planned.Succeeded)
            return DomainResult<ProductionOrder>.Refuse(planned.Refusal!.Value);

        var lineRefusal = ValidateLine(productionLineId, lineCode, lineName);
        if (lineRefusal is not null)
            return DomainResult<ProductionOrder>.Refuse(lineRefusal.Value);

        return DomainResult<ProductionOrder>.Ok(new ProductionOrder
        {
            Id = id,
            CompanyId = companyId,
            Code = "",
            ItemId = itemId,
            ProductCode = productCode,
            ProductName = productName,
            ProductType = productType,
            ProductUnit = productUnit,
            ProductionLineId = productionLineId,
            LineCode = lineCode,
            LineName = lineName,
            PlannedQuantity = planned.Value,
            ProducedQuantity = Quantity.Zero,
            Status = OrderStatus.Draft,
            CreatedAtUtc = createdAtUtc
        });
    }

    public void AssignCode(string code) => Code = code;

    public DomainRefusal? ReviseDraft(
        Guid itemId,
        string productCode,
        string productName,
        ItemType productType,
        string productUnit,
        decimal plannedQuantity,
        Guid? productionLineId,
        string? lineCode,
        string? lineName)
    {
        if (Status != OrderStatus.Draft)
            return DomainRefusal.StatusNotAllowed;

        var planned = Quantity.CreatePositive(plannedQuantity);
        if (!planned.Succeeded)
            return planned.Refusal;

        var lineRefusal = ValidateLine(productionLineId, lineCode, lineName);
        if (lineRefusal is not null)
            return lineRefusal;

        ItemId = itemId;
        ProductCode = productCode;
        ProductName = productName;
        ProductType = productType;
        ProductUnit = productUnit;
        PlannedQuantity = planned.Value;
        ProductionLineId = productionLineId;
        LineCode = lineCode;
        LineName = lineName;
        return null;
    }

    public DomainRefusal? Release()
    {
        if (Status != OrderStatus.Draft)
            return DomainRefusal.StatusNotAllowed;
        if (PlannedQuantity.Value <= 0)
            return DomainRefusal.QuantityNotPositive;
        if (ProductionLineId is null)
            return DomainRefusal.MissingActiveLine;
        if (ProductType != ItemType.ManufacturedProduct)
            return DomainRefusal.NotManufacturedProduct;

        Status = OrderStatus.Released;
        return null;
    }

    public DomainRefusal? ReportProduced(Quantity next, Quantity expected)
    {
        if (Status is not (OrderStatus.Released or OrderStatus.InProduction))
            return DomainRefusal.ProducedQuantityWrongState;
        if (expected.Value != ProducedQuantity.Value)
            return DomainRefusal.StaleProducedQuantity;
        if (next.Value <= 0)
            return Status == OrderStatus.InProduction
                ? DomainRefusal.ProducedCannotReachZero
                : DomainRefusal.QuantityNotPositive;

        ProducedQuantity = next;
        if (Status == OrderStatus.Released)
            Status = OrderStatus.InProduction;

        return null;
    }

    public DomainRefusal? Complete()
    {
        if (Status != OrderStatus.InProduction || ProducedQuantity.Value <= 0)
            return DomainRefusal.CompleteNotAllowed;

        Status = OrderStatus.Completed;
        return null;
    }

    public DomainRefusal? Cancel()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
            return DomainRefusal.StatusNotAllowed;
        if (ProducedQuantity.Value > 0 || Status == OrderStatus.InProduction)
            return DomainRefusal.CancelWithProduction;
        if (Status is not (OrderStatus.Draft or OrderStatus.Released))
            return DomainRefusal.StatusNotAllowed;

        Status = OrderStatus.Cancelled;
        return null;
    }

    private static DomainRefusal? ValidateLine(Guid? productionLineId, string? lineCode, string? lineName)
    {
        if (productionLineId is null)
            return null;

        if (string.IsNullOrWhiteSpace(lineCode) || string.IsNullOrWhiteSpace(lineName))
            return DomainRefusal.MissingActiveLine;

        return null;
    }
}
