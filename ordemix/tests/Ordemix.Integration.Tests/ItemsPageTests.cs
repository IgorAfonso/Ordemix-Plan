using System.Net;

namespace Ordemix.Integration.Tests;

public class ItemsPageTests
{
    [Fact]
    public async Task Authenticated_session_receives_html_and_the_page_does_not_use_the_database()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);

        var response = await client.GetAsync("/items");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("text/html", response.Content.Headers.ContentType?.MediaType, StringComparison.Ordinal);
        Assert.Contains("Itens", html, StringComparison.Ordinal);
        Assert.Contains("Cadastrar", html, StringComparison.Ordinal);
        AssertPageDoesNotReferenceDatabase("Index.cshtml.cs");
        AssertPageDoesNotReferenceDatabase("Index.cshtml");
    }

    private static void AssertPageDoesNotReferenceDatabase(string fileName)
    {
        var source = File.ReadAllText(Path.Combine(WebItemsDirectory(), fileName));
        Assert.DoesNotContain("DbContext", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Repository", source, StringComparison.Ordinal);
    }

    private static string WebItemsDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Ordemix.sln")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        return Path.Combine(directory.FullName, "src", "Ordemix.Web", "Pages", "Items");
    }
}
