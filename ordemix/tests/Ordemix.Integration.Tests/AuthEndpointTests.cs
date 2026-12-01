using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

public class AuthEndpointTests
{
    [Fact]
    public async Task Sign_in_me_and_sign_out_follow_the_success_envelope()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = ApiClient.Create(factory);

        var signIn = await client.PostAsJsonAsync("/api/auth/sign-in", new
        {
            email = DevelopmentSeed.UserAEmail,
            password = DevelopmentSeed.UserAPassword
        });
        using (var signInBody = await ApiClient.ReadAsync(signIn))
        {
            Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
            Assert.True(signInBody.RootElement.GetProperty("success").GetBoolean());
            Assert.False(string.IsNullOrWhiteSpace(signInBody.RootElement.GetProperty("message").GetString()));
            Assert.Equal(DevelopmentSeed.UserAId, signInBody.RootElement.GetProperty("data").GetProperty("userId").GetGuid());
            Assert.Equal(DevelopmentSeed.UserAName, signInBody.RootElement.GetProperty("data").GetProperty("name").GetString());
            Assert.Equal(DevelopmentSeed.CompanyAId, signInBody.RootElement.GetProperty("data").GetProperty("companyId").GetGuid());
            Assert.False(signInBody.RootElement.GetProperty("data").TryGetProperty("passwordHash", out _));
        }

        var me = await client.GetAsync("/api/auth/me");
        using (var meBody = await ApiClient.ReadAsync(me))
        {
            Assert.Equal(HttpStatusCode.OK, me.StatusCode);
            Assert.True(meBody.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(DevelopmentSeed.UserAId, meBody.RootElement.GetProperty("data").GetProperty("userId").GetGuid());
            Assert.Equal(DevelopmentSeed.CompanyAId, meBody.RootElement.GetProperty("data").GetProperty("companyId").GetGuid());
        }

        var signOut = await client.PostAsync("/api/auth/sign-out", null);
        using var signOutBody = await ApiClient.ReadAsync(signOut);
        Assert.Equal(HttpStatusCode.OK, signOut.StatusCode);
        Assert.True(signOutBody.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("Sessão encerrada.", signOutBody.RootElement.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, signOutBody.RootElement.GetProperty("data").ValueKind);
    }
}
