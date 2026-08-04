using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UserAccounts.Api.Data;
using UserAccounts.Api.Models;
using Xunit;

namespace UserAccounts.Api.Tests;

/// <summary>End-to-end tests through the real ASP.NET Core pipeline (routing, model
/// validation, JWT authentication middleware) — not just the service layer.</summary>
public class AuthEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(WebApplicationFactory<Program> factory)
    {
        // Fixed outside the ConfigureServices lambda: WebApplicationFactory can invoke
        // that delegate more than once while bootstrapping the test host, and a
        // Guid.NewGuid() call inside it would then produce two disconnected InMemory
        // databases instead of one consistent database for the whole test instance.
        var dbName = $"AuthEndpointsTests-{Guid.NewGuid()}";

        var isolatedFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Give each test class run its own InMemory database instance,
                // isolated from whatever name Program.cs registers by default.
                services.RemoveAll<DbContextOptions<AccountsDbContext>>();
                services.AddDbContext<AccountsDbContext>(options => options.UseInMemoryDatabase(dbName));
            });
        });
        _client = isolatedFactory.CreateClient();
    }

    [Fact]
    public async Task Register_ThenMeWithoutAToken_Returns401()
    {
        await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("integration1@example.com", "correct-horse-battery-staple", "Test User"));

        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_ThenMeWithTheIssuedToken_ReturnsTheProfile()
    {
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("integration2@example.com", "correct-horse-battery-staple", "Test User"));
        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        var meResponse = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
        var profile = await meResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal("integration2@example.com", profile!.Email);
    }

    [Fact]
    public async Task Login_WithAWrongPassword_Returns401WithAProblemDetailsBody()
    {
        await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("integration3@example.com", "correct-horse-battery-staple", "Test User"));

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("integration3@example.com", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Register_WithAnInvalidEmail_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("not-an-email", "correct-horse-battery-staple", "Test User"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
