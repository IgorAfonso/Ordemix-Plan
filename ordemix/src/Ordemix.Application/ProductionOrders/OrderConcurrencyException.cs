namespace Ordemix.Application.ProductionOrders;

public sealed class OrderConcurrencyException : Exception
{
    public OrderConcurrencyException()
        : base("The stored produced quantity changed.")
    {
    }

    public OrderConcurrencyException(Exception inner)
        : base("The stored produced quantity changed.", inner)
    {
    }
}
