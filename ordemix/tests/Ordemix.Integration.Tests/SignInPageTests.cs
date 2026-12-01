using System.Net;

namespace Ordemix.Integration.Tests;

public class SignInPageTests
{
    [Fact]
    public async Task Unsigned_request_receives_the_form_and_the_page_does_not_use_the_database()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = ApiClient.Create(factory);

        var response = await client.GetAsync("/sign-in");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Entrar", html, StringComparison.Ordinal);
        Assert.Contains("E-mail", html, StringComparison.Ordinal);
        Assert.Contains("Senha", html, StringComparison.Ordinal);
        Assert.DoesNotContain("DbContext", html, StringComparison.Ordinal);
        AssertPageDoesNotReferenceDatabase("SignIn.cshtml.cs");
        AssertPageDoesNotReferenceDatabase("SignIn.cshtml");
    }

    private static void AssertPageDoesNotReferenceDatabase(string fileName)
    {
        var source = File.ReadAllText(Path.Combine(WebPagesDirectory(), fileName));
        Assert.DoesNotContain("DbContext", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Repository", source, StringComparison.Ordinal);
    }

    private static string WebPagesDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Ordemix.sln")))
            directory = directory.Parent;

        Assert.NotNull(directory);
        return Path.Combine(directory.FullName, "src", "Ordemix.Web", "Pages");
    }
}
