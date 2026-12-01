using Ordemix.Domain.Basics;
using Ordemix.Domain.Common;
using Ordemix.Domain.ProductionOrders;

namespace Ordemix.Domain.Tests;

public class ProductionOrderTests
{
    [Fact]
    public void Draft_starts_with_zero_produced()
    {
        var order = Open();

        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(0m, order.ProducedQuantity.Value);
        Assert.Equal(-10m, order.Difference);
    }

    [Fact]
    public void Release_then_first_produced_total_moves_to_in_production()
    {
        var order = Open(line: true);
        Assert.Null(order.Release());
        Assert.Equal(OrderStatus.Released, order.Status);

        Assert.Null(order.ReportProduced(Quantity.Create(4m).Value, Quantity.Zero));

        Assert.Equal(OrderStatus.InProduction, order.Status);
        Assert.Equal(4m, order.ProducedQuantity.Value);
    }

    [Fact]
    public void In_production_can_decrease_while_remaining_above_zero()
    {
        var order = InProduction(8m);

        Assert.Null(order.ReportProduced(Quantity.Create(3m).Value, Quantity.Create(8m).Value));

        Assert.Equal(OrderStatus.InProduction, order.Status);
        Assert.Equal(3m, order.ProducedQuantity.Value);
    }

    [Fact]
    public void Reducing_produced_to_zero_is_refused_and_the_status_stays()
    {
        var order = InProduction(8m);

        var refusal = order.ReportProduced(Quantity.Zero, Quantity.Create(8m).Value);

        Assert.Equal(DomainRefusal.ProducedCannotReachZero, refusal);
        Assert.Equal(OrderStatus.InProduction, order.Status);
        Assert.Equal(8m, order.ProducedQuantity.Value);
    }

    [Fact]
    public void Skipping_status_is_refused()
    {
        var draft = Open(line: true);
        Assert.Equal(DomainRefusal.CompleteNotAllowed, draft.Complete());
        Assert.Equal(OrderStatus.Draft, draft.Status);

        Assert.Null(draft.Release());
        Assert.Equal(DomainRefusal.CompleteNotAllowed, draft.Complete());
        Assert.Equal(OrderStatus.Released, draft.Status);
    }

    [Fact]
    public void Draft_and_released_can_be_cancelled_only_with_zero_produced()
    {
        var draft = Open();
        Assert.Null(draft.Cancel());
        Assert.Equal(OrderStatus.Cancelled, draft.Status);

        var released = Open(line: true);
        Assert.Null(released.Release());
        Assert.Null(released.Cancel());
        Assert.Equal(OrderStatus.Cancelled, released.Status);
    }

    [Fact]
    public void In_production_cannot_be_cancelled()
    {
        var order = InProduction(2m);

        Assert.Equal(DomainRefusal.CancelWithProduction, order.Cancel());
        Assert.Equal(OrderStatus.InProduction, order.Status);
    }

    [Fact]
    public void Completed_and_cancelled_orders_do_not_leave_those_states()
    {
        var completed = InProduction(2m);
        Assert.Null(completed.Complete());
        Assert.Equal(DomainRefusal.StatusNotAllowed, completed.Cancel());
        Assert.Equal(DomainRefusal.ProducedQuantityWrongState, completed.ReportProduced(Quantity.Create(3m).Value, Quantity.Create(2m).Value));

        var cancelled = Open();
        Assert.Null(cancelled.Cancel());
        Assert.Equal(DomainRefusal.StatusNotAllowed, cancelled.Release());
    }

    private static ProductionOrder Open(bool line = false)
    {
        var result = ProductionOrder.OpenDraft(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            "PA-01",
            "Mesa",
            ItemType.ManufacturedProduct,
            "un",
            10m,
            line ? Guid.CreateVersion7() : null,
            line ? "LN-01" : null,
            line ? "Montagem" : null,
            DateTime.UtcNow);
        var order = result.Value!;
        order.AssignCode("OP-000001");
        return order;
    }

    private static ProductionOrder InProduction(decimal produced)
    {
        var order = Open(line: true);
        Assert.Null(order.Release());
        Assert.Null(order.ReportProduced(Quantity.Create(produced).Value, Quantity.Zero));
        return order;
    }
}
