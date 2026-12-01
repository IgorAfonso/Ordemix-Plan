using System.Net;
using System.Net.Http.Json;

namespace Ordemix.Integration.Tests;

public class ProductionCapacityEndpointTests
{
    [Fact]
    public async Task Line_and_resource_capacity_routes_follow_the_envelope_and_an_inactive_line_blocks_release()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var lineId = await ProductionOrdersEndpointTests.CreateLineAsync(client, "LN-01", "Montagem");

        var created = await client.PostAsJsonAsync("/api/production-resources", new { productionLineId = lineId, code = "MQ-01", name = "Serra" });
        using var createdBody = await ApiClient.ReadAsync(created);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.True(createdBody.RootElement.GetProperty("success").GetBoolean());
        var resourceId = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        Assert.Contains($"/api/production-resources/{resourceId}", created.Headers.Location?.ToString(), StringComparison.Ordinal);

        var list = await client.GetAsync("/api/production-resources?term=serra");
        using (var body = await ApiClient.ReadAsync(list))
        {
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(resourceId, Assert.Single(body.RootElement.GetProperty("data").EnumerateArray()).GetProperty("id").GetGuid());
        }

        var get = await client.GetAsync($"/api/production-resources/{resourceId}");
        using (var body = await ApiClient.ReadAsync(get))
        {
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
        }

        var otherLine = await ProductionOrdersEndpointTests.CreateLineAsync(client, "LN-02", "Pintura");
        var update = await client.PutAsJsonAsync($"/api/production-resources/{resourceId}", new { productionLineId = otherLine, code = "MQ-01", name = "Serra de bancada" });
        using (var body = await ApiClient.ReadAsync(update))
        {
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Serra de bancada", body.RootElement.GetProperty("data").GetProperty("name").GetString());
        }

        var deactivateResource = await client.PostAsync($"/api/production-resources/{resourceId}/deactivate", null);
        using (var body = await ApiClient.ReadAsync(deactivateResource))
        {
            Assert.Equal(HttpStatusCode.OK, deactivateResource.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.False(body.RootElement.GetProperty("data").GetProperty("isActive").GetBoolean());
        }

        var deleteResource = await client.DeleteAsync($"/api/production-resources/{resourceId}");
        using (var body = await ApiClient.ReadAsync(deleteResource))
        {
            Assert.Equal(HttpStatusCode.OK, deleteResource.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(System.Text.Json.JsonValueKind.Null, body.RootElement.GetProperty("data").ValueKind);
        }

        var itemId = await ProductionOrdersEndpointTests.CreateItemAsync(client, "PA-01", "Mesa", "ManufacturedProduct");
        var order = await client.PostAsJsonAsync("/api/production-orders", new { itemId, plannedQuantity = 2m, productionLineId = lineId });
        using var orderBody = await ApiClient.ReadAsync(order);
        var orderId = orderBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        var blockedWhileOpen = await client.PostAsync($"/api/production-lines/{lineId}/deactivate", null);
        using (var body = await ApiClient.ReadAsync(blockedWhileOpen))
        {
            Assert.Equal(HttpStatusCode.BadRequest, blockedWhileOpen.StatusCode);
            Assert.Equal("A linha possui ordem em aberto e não pode ser inativada.", body.RootElement.GetProperty("detail").GetString());
        }

        var cancel = await client.PostAsync($"/api/production-orders/{orderId}/cancel", null);
        cancel.EnsureSuccessStatusCode();
        var deactivateLine = await client.PostAsync($"/api/production-lines/{lineId}/deactivate", null);
        using (var body = await ApiClient.ReadAsync(deactivateLine))
        {
            Assert.Equal(HttpStatusCode.OK, deactivateLine.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.False(body.RootElement.GetProperty("data").GetProperty("isActive").GetBoolean());
        }

        var releaseOnInactive = await client.PostAsJsonAsync("/api/production-orders", new { itemId, plannedQuantity = 2m, productionLineId = lineId });
        using (var body = await ApiClient.ReadAsync(releaseOnInactive))
        {
            Assert.Equal(HttpStatusCode.BadRequest, releaseOnInactive.StatusCode);
            Assert.Equal("O registro está inativo.", body.RootElement.GetProperty("detail").GetString());
        }

        var blocked = await ProductionOrdersEndpointTests.CreateLineAsync(client, "LN-03", "Expedição");
        var blockedItem = await ProductionOrdersEndpointTests.CreateItemAsync(client, "PA-02", "Cadeira", "ManufacturedProduct");
        await client.PostAsJsonAsync("/api/production-orders", new { itemId = blockedItem, plannedQuantity = 1m, productionLineId = blocked });
        var refused = await client.PostAsync($"/api/production-lines/{blocked}/deactivate", null);
        using (var body = await ApiClient.ReadAsync(refused))
        {
            Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
            Assert.Equal("A linha possui ordem em aberto e não pode ser inativada.", body.RootElement.GetProperty("detail").GetString());
        }

        var free = await ProductionOrdersEndpointTests.CreateLineAsync(client, "LN-04", "Livre");
        var deleted = await client.DeleteAsync($"/api/production-lines/{free}");
        using (var body = await ApiClient.ReadAsync(deleted))
        {
            Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(System.Text.Json.JsonValueKind.Null, body.RootElement.GetProperty("data").ValueKind);
        }
    }
}
