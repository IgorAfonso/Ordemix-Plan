namespace Ordemix.Domain.Common;

public readonly record struct Quantity
{
    public const int MaxScale = 3;
    public const int MaxPrecision = 18;

    private const decimal PrecisionLimit = 1_000_000_000_000_000m;

    public decimal Value { get; }

    private Quantity(decimal value) => Value = value;

    public static DomainResult<Quantity> Create(decimal value)
    {
        if (decimal.Abs(value) >= PrecisionLimit)
            return DomainResult<Quantity>.Refuse(DomainRefusal.QuantityPrecisionExceeded);

        var thousandths = value * 1000m;
        if (thousandths != decimal.Truncate(thousandths))
            return DomainResult<Quantity>.Refuse(DomainRefusal.QuantityScaleExceeded);

        return DomainResult<Quantity>.Ok(new Quantity(value));
    }

    public static DomainResult<Quantity> CreatePositive(decimal value)
    {
        var created = Create(value);
        if (!created.Succeeded)
            return created;

        return created.Value.Value <= 0
            ? DomainResult<Quantity>.Refuse(DomainRefusal.QuantityNotPositive)
            : created;
    }

    public static Quantity Zero => new(0m);
}
