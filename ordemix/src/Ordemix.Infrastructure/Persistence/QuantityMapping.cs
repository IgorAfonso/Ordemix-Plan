using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordemix.Domain.Common;

namespace Ordemix.Infrastructure.Persistence;

internal static class QuantityMapping
{
    public static PropertyBuilder<Quantity> AsQuantity(this PropertyBuilder<Quantity> property)
    {
        property.HasConversion(quantity => quantity.Value, value => Rehydrate(value)).HasPrecision(18, 3);
        return property;
    }

    public static PropertyBuilder<Quantity> AsConcurrencyQuantity(this PropertyBuilder<Quantity> property)
    {
        property.AsQuantity().IsConcurrencyToken();
        return property;
    }

    private static Quantity Rehydrate(decimal value)
    {
        var created = Quantity.Create(value);
        return created.Succeeded ? created.Value : Quantity.Zero;
    }
}
