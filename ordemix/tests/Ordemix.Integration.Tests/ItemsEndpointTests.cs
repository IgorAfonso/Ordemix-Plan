using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

public class ItemsEndpointTests
{
    [Fact]
    public async Task Create_returns_201_with_location_and_the_success_envelope()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);

        var response = await client.PostAsJsonAsync("/api/items", Item("PA-01", "Mesa", "ManufacturedProduct", "un"));
        using var body = await ApiClient.ReadAsync(response);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(body.RootElement.GetProperty("success").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(body.RootElement.GetProperty("message").GetString()));
        var id = body.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        Assert.Contains($"/api/items/{id}", response.Headers.Location?.ToString(), StringComparison.Ordinal);
        Assert.Equal("PA-01", body.RootElement.GetProperty("data").GetProperty("code").GetString());
        Assert.True(body.RootElement.GetProperty("data").GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task List_returns_the_company_items_and_matches_code_or_name_ignoring_case()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        await client.PostAsJsonAsync("/api/items", Item("PA-01", "Mesa", "ManufacturedProduct", "un"));
        await client.PostAsJsonAsync("/api/items", Item("CP-01", "Parafuso", "Component", "un"));
        await client.PostAsJsonAsync("/api/items", Item("MP-01", "Chapa", "RawMaterial", "kg"));

        var byCode = await client.GetAsync("/api/items?term=pa-01");
        using var byCodeBody = await ApiClient.ReadAsync(byCode);
        var byName = await client.GetAsync("/api/items?term=CHAPA");
        using var byNameBody = await ApiClient.ReadAsync(byName);

        Assert.Equal(HttpStatusCode.OK, byCode.StatusCode);
        Assert.True(byCodeBody.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("PA-01", SingleCode(byCodeBody));
        Assert.Equal(HttpStatusCode.OK, byName.StatusCode);
        Assert.Equal("MP-01", SingleCode(byNameBody));
    }

    [Fact]
    public async Task Get_update_deactivate_and_delete_follow_the_success_envelope()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var created = await client.PostAsJsonAsync("/api/items", Item("PA-01", "Mesa", "ManufacturedProduct", "un"));
        using var createdBody = await ApiClient.ReadAsync(created);
        var id = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();

        var get = await client.GetAsync($"/api/items/{id}");
        using (var body = await ApiClient.ReadAsync(get))
        {
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Mesa", body.RootElement.GetProperty("data").GetProperty("name").GetString());
        }

        var update = await client.PutAsJsonAsync($"/api/items/{id}", new
        {
            name = "Mesa retangular",
            type = "ManufacturedProduct",
            unitOfMeasure = "un"
        });
        using (var body = await ApiClient.ReadAsync(update))
        {
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Mesa retangular", body.RootElement.GetProperty("data").GetProperty("name").GetString());
            Assert.Equal("PA-01", body.RootElement.GetProperty("data").GetProperty("code").GetString());
        }

        var deactivate = await client.PostAsync($"/api/items/{id}/deactivate", null);
        using (var body = await ApiClient.ReadAsync(deactivate))
        {
            Assert.Equal(HttpStatusCode.OK, deactivate.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.False(body.RootElement.GetProperty("data").GetProperty("isActive").GetBoolean());
        }

        var disposable = await client.PostAsJsonAsync("/api/items", Item("CP-09", "Parafuso", "Component", "un"));
        using var disposableBody = await ApiClient.ReadAsync(disposable);
        var disposableId = disposableBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        var delete = await client.DeleteAsync($"/api/items/{disposableId}");
        using var deleteBody = await ApiClient.ReadAsync(delete);
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.True(deleteBody.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(JsonValueKind.Null, deleteBody.RootElement.GetProperty("data").ValueKind);

        var missing = await client.GetAsync($"/api/items/{disposableId}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Get_of_another_company_item_is_not_found()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var companyA = await ApiClient.SignInCompanyAAsync(factory);
        var created = await companyA.PostAsJsonAsync("/api/items", Item("PA-01", "Mesa", "ManufacturedProduct", "un"));
        using var createdBody = await ApiClient.ReadAsync(created);
        var id = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();

        using var companyB = await ApiClient.SignInAsync(factory, DevelopmentSeed.UserBEmail, DevelopmentSeed.UserBPassword);
        var response = await companyB.GetAsync($"/api/items/{id}");
        using var body = await ApiClient.ReadAsync(response);
        var list = await companyB.GetAsync("/api/items?term=PA-01");
        using var listBody = await ApiClient.ReadAsync(list);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(404, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Registro não encontrado.", body.RootElement.GetProperty("detail").GetString());
        Assert.Equal(0, listBody.RootElement.GetProperty("data").GetArrayLength());
    }

    private static object Item(string code, string name, string type, string unit) => new
    {
        code,
        name,
        type,
        unitOfMeasure = unit
    };

    private static string? SingleCode(JsonDocument document)
    {
        var data = document.RootElement.GetProperty("data");
        Assert.Equal(JsonValueKind.Array, data.ValueKind);
        Assert.Equal(1, data.GetArrayLength());
        return data[0].GetProperty("code").GetString();
    }
}
