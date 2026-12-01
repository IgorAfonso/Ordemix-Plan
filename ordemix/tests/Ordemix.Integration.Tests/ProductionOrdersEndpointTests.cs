using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ordemix.Integration.Tests;

public class ProductionOrdersEndpointTests
{
    [Fact]
    public async Task Order_routes_overview_and_the_conflict_follow_the_envelope()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var itemId = await CreateItemAsync(client, "PA-01", "Mesa", "ManufacturedProduct");
        var lineId = await CreateLineAsync(client, "LN-01", "Montagem");

        var created = await client.PostAsJsonAsync("/api/production-orders", new { itemId, plannedQuantity = 10m, productionLineId = lineId });
        using var createdBody = await ApiClient.ReadAsync(created);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.True(createdBody.RootElement.GetProperty("success").GetBoolean());
        var order = createdBody.RootElement.GetProperty("data");
        var orderId = order.GetProperty("id").GetGuid();
        Assert.StartsWith("OP-", order.GetProperty("code").GetString(), StringComparison.Ordinal);
        Assert.Equal("Draft", order.GetProperty("status").GetString());
        Assert.Equal(0m, order.GetProperty("producedQuantity").GetDecimal());
        Assert.Contains($"/api/production-orders/{orderId}", created.Headers.Location?.ToString(), StringComparison.Ordinal);

        var list = await client.GetAsync("/api/production-orders?term=mesa");
        using (var body = await ApiClient.ReadAsync(list))
        {
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            var row = Assert.Single(body.RootElement.GetProperty("data").EnumerateArray());
            Assert.Equal(orderId, row.GetProperty("id").GetGuid());
            Assert.False(row.TryGetProperty("structure", out _));
        }

        var get = await client.GetAsync($"/api/production-orders/{orderId}");
        using (var body = await ApiClient.ReadAsync(get))
        {
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(0, body.RootElement.GetProperty("data").GetProperty("structure").GetArrayLength());
        }

        var update = await client.PutAsJsonAsync($"/api/production-orders/{orderId}", new { itemId, plannedQuantity = 12m, productionLineId = lineId });
        using (var body = await ApiClient.ReadAsync(update))
        {
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(12m, body.RootElement.GetProperty("data").GetProperty("plannedQuantity").GetDecimal());
        }

        var release = await client.PostAsync($"/api/production-orders/{orderId}/release", null);
        using (var body = await ApiClient.ReadAsync(release))
        {
            Assert.Equal(HttpStatusCode.OK, release.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Released", body.RootElement.GetProperty("data").GetProperty("status").GetString());
        }

        var produced = await client.PostAsJsonAsync($"/api/production-orders/{orderId}/produced-quantity", new { producedQuantity = 4m, expectedProducedQuantity = 0m });
        using (var body = await ApiClient.ReadAsync(produced))
        {
            Assert.Equal(HttpStatusCode.OK, produced.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("InProduction", body.RootElement.GetProperty("data").GetProperty("status").GetString());
            Assert.Equal(4m, body.RootElement.GetProperty("data").GetProperty("producedQuantity").GetDecimal());
        }

        var conflict = await client.PostAsJsonAsync($"/api/production-orders/{orderId}/produced-quantity", new { producedQuantity = 6m, expectedProducedQuantity = 0m });
        using (var body = await ApiClient.ReadAsync(conflict))
        {
            Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
            Assert.Equal("A quantidade produzida foi alterada por outra gravação. Consulte a ordem novamente.", body.RootElement.GetProperty("detail").GetString());
        }

        var complete = await client.PostAsync($"/api/production-orders/{orderId}/complete", null);
        using (var body = await ApiClient.ReadAsync(complete))
        {
            Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Completed", body.RootElement.GetProperty("data").GetProperty("status").GetString());
        }

        var otherItem = await CreateItemAsync(client, "PA-02", "Cadeira", "ManufacturedProduct");
        var draft = await client.PostAsJsonAsync("/api/production-orders", new { itemId = otherItem, plannedQuantity = 1m });
        using var draftBody = await ApiClient.ReadAsync(draft);
        var draftId = draftBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        var cancel = await client.PostAsync($"/api/production-orders/{draftId}/cancel", null);
        using (var body = await ApiClient.ReadAsync(cancel))
        {
            Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Cancelled", body.RootElement.GetProperty("data").GetProperty("status").GetString());
        }

        var overview = await client.GetAsync("/api/production-overview");
        using (var body = await ApiClient.ReadAsync(overview))
        {
            Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Indicadores consultados.", body.RootElement.GetProperty("message").GetString());
            Assert.Equal(1, body.RootElement.GetProperty("data").GetProperty("completedCount").GetInt32());
            Assert.Equal(1, body.RootElement.GetProperty("data").GetProperty("cancelledCount").GetInt32());
        }

        var component = await CreateItemAsync(client, "CP-01", "Parafuso", "Component");
        var refused = await client.PostAsJsonAsync("/api/production-orders", new { itemId = component, plannedQuantity = 1m });
        using var refusedBody = await ApiClient.ReadAsync(refused);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Equal("Só produto fabricado pode receber ordem.", refusedBody.RootElement.GetProperty("detail").GetString());
    }

    internal static async Task<Guid> CreateItemAsync(HttpClient client, string code, string name, string type)
    {
        var response = await client.PostAsJsonAsync("/api/items", new { code, name, type, unitOfMeasure = "un" });
        using var body = await ApiClient.ReadAsync(response);
        response.EnsureSuccessStatusCode();
        return body.RootElement.GetProperty("data").GetProperty("id").GetGuid();
    }

    internal static async Task<Guid> CreateLineAsync(HttpClient client, string code, string name)
    {
        var response = await client.PostAsJsonAsync("/api/production-lines", new { code, name });
        using var body = await ApiClient.ReadAsync(response);
        response.EnsureSuccessStatusCode();
        return body.RootElement.GetProperty("data").GetProperty("id").GetGuid();
    }
}
