using System.Net;
using System.Net.Http.Json;

namespace Ordemix.Integration.Tests;

public class ProductionLinesEndpointTests
{
    [Fact]
    public async Task Create_list_get_and_rename_follow_the_success_envelope()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);

        var created = await client.PostAsJsonAsync("/api/production-lines", new { code = "LN-01", name = "Montagem" });
        using var createdBody = await ApiClient.ReadAsync(created);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.True(createdBody.RootElement.GetProperty("success").GetBoolean());
        var id = createdBody.RootElement.GetProperty("data").GetProperty("id").GetGuid();
        Assert.Contains($"/api/production-lines/{id}", created.Headers.Location?.ToString(), StringComparison.Ordinal);

        var list = await client.GetAsync("/api/production-lines?term=montagem");
        using (var body = await ApiClient.ReadAsync(list))
        {
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("LN-01", Assert.Single(body.RootElement.GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        }

        var get = await client.GetAsync($"/api/production-lines/{id}");
        using (var body = await ApiClient.ReadAsync(get))
        {
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Montagem", body.RootElement.GetProperty("data").GetProperty("name").GetString());
        }

        var update = await client.PutAsJsonAsync($"/api/production-lines/{id}", new { name = "Montagem final" });
        using (var body = await ApiClient.ReadAsync(update))
        {
            Assert.Equal(HttpStatusCode.OK, update.StatusCode);
            Assert.True(body.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal("Montagem final", body.RootElement.GetProperty("data").GetProperty("name").GetString());
            Assert.Equal("LN-01", body.RootElement.GetProperty("data").GetProperty("code").GetString());
        }
    }
}
