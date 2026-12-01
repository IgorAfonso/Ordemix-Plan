using Ordemix.Domain.Common;
using Ordemix.Domain.ProductEngineering;

namespace Ordemix.Domain.Tests;

public class StructureGraphTests
{
    private static readonly Guid Product = Guid.Parse("018f0000-0000-7000-8000-0000000000a1");
    private static readonly Guid Child = Guid.Parse("018f0000-0000-7000-8000-0000000000a2");
    private static readonly Guid Grandchild = Guid.Parse("018f0000-0000-7000-8000-0000000000a3");
    private static readonly Guid OtherParent = Guid.Parse("018f0000-0000-7000-8000-0000000000a4");

    [Fact]
    public void Direct_cycle_is_refused()
    {
        var edges = new[] { new StructureGraph.Edge(Product, Child) };

        Assert.Equal(DomainRefusal.StructureCycle, StructureGraph.CanAdd(edges, Child, Product));
        Assert.Equal(DomainRefusal.StructureCycle, StructureGraph.CanAdd(edges, Product, Product));
    }

    [Fact]
    public void Cycle_with_one_intermediate_level_is_refused()
    {
        var edges = new[]
        {
            new StructureGraph.Edge(Product, Child),
            new StructureGraph.Edge(Child, Grandchild)
        };

        Assert.Equal(DomainRefusal.StructureCycle, StructureGraph.CanAdd(edges, Grandchild, Product));
    }

    [Fact]
    public void Repeated_component_on_the_same_parent_is_refused()
    {
        var edges = new[] { new StructureGraph.Edge(Product, Child) };

        Assert.Equal(DomainRefusal.StructureDuplicateComponent, StructureGraph.CanAdd(edges, Product, Child));
    }

    [Fact]
    public void The_same_component_under_another_parent_is_allowed()
    {
        var edges = new[] { new StructureGraph.Edge(Product, Child) };

        Assert.Null(StructureGraph.CanAdd(edges, OtherParent, Child));
    }
}
