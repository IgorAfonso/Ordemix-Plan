using System.Net;
using System.Net.Http.Json;

namespace Ordemix.Integration.Tests;

public class ProductionOrdersPageTests
{
    [Fact]
    public async Task Authenticated_session_receives_the_order_and_overview_pages()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var itemId = await ProductionOrdersEndpointTests.CreateItemAsync(client, "PA-01", "Mesa", "ManufacturedProduct");
        var created = await client.PostAsJsonAsync("/api/production-orders", new { itemId, plannedQuantity = 1m });
        using var createdBody = await ApiClient.ReadAsync(created);
        var orderId = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();

        var list = await client.GetAsync("/production-orders");
        var detail = await client.GetAsync($"/production-orders/{orderId}");
        var overview = await client.GetAsync("/overview");

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Contains("Ordens de fabricação", await list.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Contains("Diferença", await detail.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
        Assert.Contains("Indicadores", await overview.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        AssertPage("ProductionOrders", "Index.cshtml");
        AssertPage("ProductionOrders", "Index.cshtml.cs");
        AssertPage("ProductionOrders", "Detail.cshtml");
        AssertPage("ProductionOrders", "Detail.cshtml.cs");
        AssertPage("Overview", "Index.cshtml");
        AssertPage("Overview", "Index.cshtml.cs");
    }

    private static void AssertPage(string folder, string fileName)
    {
        var source = File.ReadAllText(Path.Combine(WebPages(folder), fileName));
        Assert.DoesNotContain("DbContext", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Repository", source, StringComparison.Ordinal);
    }

    private static string WebPages(string folder)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Ordemix.sln")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        return Path.Combine(directory.FullName, "src", "Ordemix.Web", "Pages", folder);
    }
}
