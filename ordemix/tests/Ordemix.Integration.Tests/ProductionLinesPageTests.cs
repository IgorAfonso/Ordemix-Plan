using System.Net;

namespace Ordemix.Integration.Tests;

public class ProductionLinesPageTests
{
    [Fact]
    public async Task Authenticated_session_receives_the_lines_page()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);

        var response = await client.GetAsync("/production-lines");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("text/html", response.Content.Headers.ContentType?.MediaType, StringComparison.Ordinal);
        Assert.Contains("Linhas e recursos", html, StringComparison.Ordinal);
        AssertSource("Index.cshtml");
        AssertSource("Index.cshtml.cs");
    }

    private static void AssertSource(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Ordemix.sln")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        var source = File.ReadAllText(Path.Combine(directory.FullName, "src", "Ordemix.Web", "Pages", "ProductionLines", fileName));
        Assert.DoesNotContain("DbContext", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Repository", source, StringComparison.Ordinal);
    }
}
