using System.Net;
using System.Net.Http.Json;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

public class TenantIsolationTests
{
    [Fact]
    public async Task Another_company_receives_not_found_for_structure_line_resource_and_order()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var owner = await ApiClient.SignInCompanyAAsync(factory);
        var itemId = await ProductionOrdersEndpointTests.CreateItemAsync(owner, "PA-01", "Mesa", "ManufacturedProduct");
        var componentId = await ProductionOrdersEndpointTests.CreateItemAsync(owner, "CP-01", "Parafuso", "Component");
        var lineId = await ProductionOrdersEndpointTests.CreateLineAsync(owner, "LN-01", "Montagem");
        var resource = await owner.PostAsJsonAsync("/api/production-resources", new { productionLineId = lineId, code = "MQ-01", name = "Serra" });
        using var resourceBody = await ApiClient.ReadAsync(resource);
        var resourceId = resourceBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        await owner.PostAsJsonAsync($"/api/items/{itemId}/structure/lines", new { componentItemId = componentId, quantity = 1m });
        var order = await owner.PostAsJsonAsync("/api/production-orders", new { itemId, plannedQuantity = 1m, productionLineId = lineId });
        using var orderBody = await ApiClient.ReadAsync(order);
        var orderId = orderBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();

        using var other = await ApiClient.SignInAsync(factory, DevelopmentSeed.UserBEmail, DevelopmentSeed.UserBPassword);

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/items/{itemId}/structure")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/production-lines/{lineId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/production-resources/{resourceId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/production-orders/{orderId}")).StatusCode);
    }
}
