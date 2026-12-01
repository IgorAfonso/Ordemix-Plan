using Ordemix.Domain.Common;

namespace Ordemix.Domain.Tests;

public class QuantityTests
{
    [Fact]
    public void Create_accepts_up_to_three_decimal_places()
    {
        var result = Quantity.Create(1.234m);

        Assert.True(result.Succeeded);
        Assert.Equal(1.234m, result.Value!.Value);
    }

    [Fact]
    public void Create_accepts_trailing_zeros_beyond_three_places_when_the_value_fits()
    {
        var result = Quantity.Create(1.2300m);

        Assert.True(result.Succeeded);
        Assert.Equal(1.23m, result.Value!.Value);
    }

    [Fact]
    public void Create_rejects_a_fourth_decimal_place_without_rounding()
    {
        var result = Quantity.Create(1.2345m);

        Assert.False(result.Succeeded);
        Assert.Equal(DomainRefusal.QuantityScaleExceeded, result.Refusal);
    }

    [Fact]
    public void Create_accepts_zero_and_a_negative_value_inside_the_scale()
    {
        Assert.True(Quantity.Create(0m).Succeeded);
        Assert.Equal(-1.5m, Quantity.Create(-1.5m).Value!.Value);
    }

    [Fact]
    public void Create_accepts_the_maximum_precision_of_eighteen_with_scale_three()
    {
        var result = Quantity.Create(999999999999999.999m);

        Assert.True(result.Succeeded);
        Assert.Equal(999999999999999.999m, result.Value!.Value);
    }

    [Fact]
    public void Create_rejects_a_value_that_does_not_fit_precision_eighteen_scale_three()
    {
        var result = Quantity.Create(1000000000000000m);

        Assert.False(result.Succeeded);
        Assert.Equal(DomainRefusal.QuantityPrecisionExceeded, result.Refusal);
    }
}
