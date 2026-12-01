using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;

namespace Ordemix.Domain.Tests;

public class ProductionResourceTests
{
    [Fact]
    public void Code_is_immutable_and_the_resource_keeps_exactly_one_line()
    {
        var line = Guid.CreateVersion7();
        var created = ProductionResource.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), line, "MQ-01", "Serra");
        var resource = created.Value!;

        Assert.Equal(DomainRefusal.ImmutableCode, resource.RejectCodeChange("OUTRO"));
        Assert.Equal("MQ-01", resource.Code);
        Assert.Equal(line, resource.ProductionLineId);

        var otherLine = Guid.CreateVersion7();
        Assert.True(resource.Move(otherLine, "Serra de bancada").Succeeded);
        Assert.Equal(otherLine, resource.ProductionLineId);
        Assert.Equal("MQ-01", resource.Code);
    }

    [Fact]
    public void A_resource_cannot_be_created_without_a_line()
    {
        var created = ProductionResource.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.Empty, "MQ-01", "Serra");

        Assert.Equal(DomainRefusal.ResourceLineInactive, created.Refusal);
    }
}
