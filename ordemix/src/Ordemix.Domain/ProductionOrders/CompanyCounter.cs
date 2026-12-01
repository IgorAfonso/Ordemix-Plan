namespace Ordemix.Domain.ProductionOrders;

public sealed class CompanyCounter
{
    public const string ProductionOrderSeries = "ProductionOrder";

    private CompanyCounter()
    {
        Series = "";
    }

    public Guid CompanyId { get; private set; }
    public string Series { get; private set; }
    public int NextNumber { get; private set; }

    public static CompanyCounter Start(Guid companyId, string series) => new()
    {
        CompanyId = companyId,
        Series = series,
        NextNumber = 1
    };

    public int TakeNext()
    {
        var current = NextNumber;
        NextNumber = current + 1;
        return current;
    }

    public static string FormatOrderCode(int number) => $"OP-{number:D6}";
}
