using System.Net.Http.Json;
using System.Text.Json;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

internal static class ApiClient
{
    public static HttpClient Create(OrdemixWebApplicationFactory factory) =>
        factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

    public static async Task<HttpClient> SignInAsync(OrdemixWebApplicationFactory factory, string email, string password)
    {
        var client = Create(factory);
        var response = await client.PostAsJsonAsync("/api/auth/sign-in", new { email, password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    public static Task<HttpClient> SignInCompanyAAsync(OrdemixWebApplicationFactory factory) =>
        SignInAsync(factory, DevelopmentSeed.UserAEmail, DevelopmentSeed.UserAPassword);

    public static async Task<JsonDocument> ReadAsync(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(json);
    }
}
