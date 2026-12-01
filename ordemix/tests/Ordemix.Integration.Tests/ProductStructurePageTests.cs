using System.Net;

namespace Ordemix.Integration.Tests;

public class ProductStructurePageTests
{
    [Fact]
    public async Task Authenticated_session_receives_the_structure_page()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var itemId = await ProductionOrdersEndpointTests.CreateItemAsync(client, "PA-01", "Mesa", "ManufacturedProduct");

        var response = await client.GetAsync($"/items/{itemId}/structure");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("text/html", response.Content.Headers.ContentType?.MediaType, StringComparison.Ordinal);
        Assert.Contains("Estrutura", html, StringComparison.Ordinal);
        AssertSource("Structure.cshtml");
        AssertSource("Structure.cshtml.cs");
    }

    private static void AssertSource(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Ordemix.sln")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        var source = File.ReadAllText(Path.Combine(directory.FullName, "src", "Ordemix.Web", "Pages", "Items", fileName));
        Assert.DoesNotContain("DbContext", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Repository", source, StringComparison.Ordinal);
    }
}
