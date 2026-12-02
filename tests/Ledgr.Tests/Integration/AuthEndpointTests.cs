using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Ledgr.Api.Contracts;

namespace Ledgr.Tests.Api;

public sealed class AuthEndpointTests
{
    [Fact]
    public async Task ProtectedEndpoints_WithoutToken_Return401()
    {
        await using var factory = new LedgrApiFactory();
        using var client = factory.CreateClient();

        (await client.GetAsync("/api/products")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/api/orders")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/api/inventory/movements")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await client.GetAsync("/api/dashboard/kpis")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RegisterAndLogin_ReturnValidJwtAndMeEndpointReturnsUser()
    {
        await using var factory = new LedgrApiFactory();
        using var client = factory.CreateClient();

        var register = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "operator@example.com",
            fullName = "Jane Operator",
            password = "StrongPassword123!"
        });
        register.StatusCode.Should().Be(HttpStatusCode.Created);

        var registered = await register.Content.ReadFromJsonAsync<AuthResponseDto>();
        registered!.Token.Should().NotBeNullOrWhiteSpace();
        registered.User.Email.Should().Be("operator@example.com");
        registered.User.Role.Should().Be("Operator");

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "operator@example.com",
            password = "StrongPassword123!"
        });
        login.StatusCode.Should().Be(HttpStatusCode.OK);
        var loggedIn = await login.Content.ReadFromJsonAsync<AuthResponseDto>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loggedIn!.Token);
        var me = await client.GetFromJsonAsync<UserDto>("/api/auth/me");
        me!.Email.Should().Be("operator@example.com");
        me.FullName.Should().Be("Jane Operator");
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        await using var factory = new LedgrApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "user@example.com",
            fullName = "Test User",
            password = "StrongPassword123!"
        });

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "user@example.com",
            password = "WrongPassword!"
        });

        login.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

