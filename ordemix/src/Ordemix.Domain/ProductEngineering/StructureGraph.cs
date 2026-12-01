using Ordemix.Domain.Common;

namespace Ordemix.Domain.ProductEngineering;

public static class StructureGraph
{
    public readonly record struct Edge(Guid ParentId, Guid ComponentId);

    public static DomainRefusal? CanAdd(IEnumerable<Edge> edges, Guid parentId, Guid componentId)
    {
        var existing = edges as IReadOnlyCollection<Edge> ?? edges.ToArray();
        if (existing.Any(edge => edge.ParentId == parentId && edge.ComponentId == componentId))
            return DomainRefusal.StructureDuplicateComponent;

        if (parentId == componentId || Reaches(existing, componentId, parentId))
            return DomainRefusal.StructureCycle;

        return null;
    }

    private static bool Reaches(IReadOnlyCollection<Edge> edges, Guid start, Guid target)
    {
        var pending = new Queue<Guid>();
        var seen = new HashSet<Guid> { start };
        pending.Enqueue(start);
        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            foreach (var edge in edges)
            {
                if (edge.ParentId != current || !seen.Add(edge.ComponentId))
                    continue;
                if (edge.ComponentId == target)
                    return true;

                pending.Enqueue(edge.ComponentId);
            }
        }

        return false;
    }
}
