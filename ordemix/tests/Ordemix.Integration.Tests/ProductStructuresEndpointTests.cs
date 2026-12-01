using System.Net;
using System.Net.Http.Json;

namespace Ordemix.Integration.Tests;

public class ProductStructuresEndpointTests
{
    [Fact]
    public async Task Structure_routes_return_a_two_level_tree_and_remove_only_the_direct_edge()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var parent = await ProductionOrdersEndpointTests.CreateItemAsync(client, "PA-01", "Mesa", "ManufacturedProduct");
        var child = await ProductionOrdersEndpointTests.CreateItemAsync(client, "SC-01", "Tampo", "ManufacturedProduct");
        var grandchild = await ProductionOrdersEndpointTests.CreateItemAsync(client, "CP-01", "Parafuso", "Component");

        var first = await client.PostAsJsonAsync($"/api/items/{parent}/structure/lines", new { componentItemId = child, quantity = 2m });
        using (var body = await ApiClient.ReadAsync(first))
        {
            Assert.Equal(HttpStatusCode.Created, first.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Contains($"/api/items/{parent}/structure", first.Headers.Location?.ToString(), StringComparison.Ordinal);
        }

        var second = await client.PostAsJsonAsync($"/api/items/{child}/structure/lines", new { componentItemId = grandchild, quantity = 4m });
        second.EnsureSuccessStatusCode();

        var tree = await client.GetAsync($"/api/items/{parent}/structure");
        using (var body = await ApiClient.ReadAsync(tree))
        {
            Assert.Equal(HttpStatusCode.OK, tree.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            var node = body.RootElement.GetProperty("data").GetProperty("components")[0];
            Assert.Equal("SC-01", node.GetProperty("code").GetString());
            Assert.Equal("CP-01", node.GetProperty("components")[0].GetProperty("code").GetString());
        }

        var changed = await client.PatchAsJsonAsync($"/api/items/{parent}/structure/lines/{child}", new { quantity = 3m });
        using (var body = await ApiClient.ReadAsync(changed))
        {
            Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(3m, body.RootElement.GetProperty("data").GetProperty("components")[0].GetProperty("quantity").GetDecimal());
        }

        var removed = await client.DeleteAsync($"/api/items/{parent}/structure/lines/{child}");
        using (var body = await ApiClient.ReadAsync(removed))
        {
            Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(System.Text.Json.JsonValueKind.Null, body.RootElement.GetProperty("data").ValueKind);
        }

        var childTree = await client.GetAsync($"/api/items/{child}/structure");
        using var childBody = await ApiClient.ReadAsync(childTree);
        Assert.Equal("CP-01", childBody.RootElement.GetProperty("data").GetProperty("components")[0].GetProperty("code").GetString());
    }
}
