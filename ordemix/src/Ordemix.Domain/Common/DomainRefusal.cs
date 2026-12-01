namespace Ordemix.Domain.Common;

public enum DomainRefusal
{
    MissingCode,
    MissingName,
    MissingType,
    MissingUnit,
    CodeTooLong,
    NameTooLong,
    UnitTooLong,
    EmailTooLong,
    DuplicateItemCode,
    ImmutableCode,
    InvalidCredentials,
    QuantityScaleExceeded,
    QuantityPrecisionExceeded,
    QuantityNotPositive,
    InUse,
    NotFound,
    StatusNotAllowed,
    InactiveRecord,
    DuplicateLineCode,
    DuplicateResourceCode,
    StructureNotManufactured,
    StructureCycle,
    StructureDuplicateComponent,
    LineHasOpenOrder,
    CancelWithProduction,
    CompleteNotAllowed,
    ProducedQuantityWrongState,
    ProducedCannotReachZero,
    StaleProducedQuantity,
    MissingActiveLine,
    NotManufacturedProduct,
    ResourceLineInactive
}

public readonly record struct DomainResult<T>
{
    public T? Value { get; }
    public DomainRefusal? Refusal { get; }
    public bool Succeeded => Refusal is null;

    private DomainResult(T? value, DomainRefusal? refusal)
    {
        Value = value;
        Refusal = refusal;
    }

    public static DomainResult<T> Ok(T value) => new(value, null);

    public static DomainResult<T> Refuse(DomainRefusal refusal) => new(default, refusal);
}
