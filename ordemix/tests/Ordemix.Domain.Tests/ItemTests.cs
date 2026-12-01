using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Domain.Tests;

public class ItemTests
{
    private static readonly Guid CompanyId = Guid.Parse("018f0000-0000-7000-8000-000000000001");

    [Fact]
    public void Create_trims_required_fields_and_keeps_the_code_key()
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, "  pa-01  ", "  Mesa  ", ItemType.ManufacturedProduct, " un ");

        Assert.True(result.Succeeded);
        var item = result.Value!;
        Assert.Equal("pa-01", item.Code);
        Assert.Equal("PA-01", item.CodeKey);
        Assert.Equal("Mesa", item.Name);
        Assert.Equal("mesa", item.NameSearch);
        Assert.Equal("un", item.UnitOfMeasure);
        Assert.True(item.IsActive);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_a_missing_code(string? code)
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, code, "Mesa", ItemType.ManufacturedProduct, "un");

        Assert.Equal(DomainRefusal.MissingCode, result.Refusal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_a_missing_name(string? name)
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", name, ItemType.ManufacturedProduct, "un");

        Assert.Equal(DomainRefusal.MissingName, result.Refusal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_a_missing_unit(string? unit)
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, unit);

        Assert.Equal(DomainRefusal.MissingUnit, result.Refusal);
    }

    [Fact]
    public void Create_rejects_a_code_longer_than_40_characters()
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, new string('A', 41), "Mesa", ItemType.Component, "un");

        Assert.Equal(DomainRefusal.CodeTooLong, result.Refusal);
    }

    [Fact]
    public void Code_is_immutable_when_a_different_code_is_requested()
    {
        var item = CreateItem();

        var refusal = item.RejectCodeChange("OUTRO");

        Assert.Equal(DomainRefusal.ImmutableCode, refusal);
        Assert.Equal("PA-01", item.Code);
    }

    [Fact]
    public void Same_code_with_different_casing_is_not_a_change()
    {
        var item = CreateItem();

        Assert.Null(item.RejectCodeChange(" pa-01 "));
        Assert.Equal("PA-01", item.Code);
    }

    [Fact]
    public void Inactive_item_remains_consultable()
    {
        var item = CreateItem();

        item.Deactivate();

        Assert.False(item.IsActive);
        Assert.Equal("PA-01", item.Code);
        Assert.Equal("Mesa", item.Name);
        Assert.Equal(ItemType.ManufacturedProduct, item.Type);
        Assert.Equal("un", item.UnitOfMeasure);
    }

    [Fact]
    public void ChangeDetails_updates_name_and_unit_and_keeps_the_code()
    {
        var item = CreateItem();

        var changed = item.ChangeDetails("Mesa retangular", ItemType.Component, "pc");

        Assert.True(changed.Succeeded);
        Assert.Equal("PA-01", item.Code);
        Assert.Equal("Mesa retangular", item.Name);
        Assert.Equal("mesa retangular", item.NameSearch);
        Assert.Equal(ItemType.Component, item.Type);
        Assert.Equal("pc", item.UnitOfMeasure);
    }

    private static Item CreateItem()
    {
        var result = Item.Create(Guid.CreateVersion7(), CompanyId, "PA-01", "Mesa", ItemType.ManufacturedProduct, "un");
        return result.Value!;
    }
}
