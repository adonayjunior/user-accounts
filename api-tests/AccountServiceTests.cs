using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserAccounts.Api.Data;
using UserAccounts.Api.Models;
using UserAccounts.Api.Services;
using Xunit;

namespace UserAccounts.Api.Tests;

public class AccountServiceTests
{
    private static AccountService NewService()
    {
        var dbOptions = new DbContextOptionsBuilder<AccountsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var dbContext = new AccountsDbContext(dbOptions);
        var passwordHasher = new PasswordHasher<User>();
        var jwtOptions = Options.Create(new JwtOptions
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            SigningKey = "unit-test-signing-key-at-least-32-characters-long",
            ExpiryMinutes = 5,
        });
        var tokenGenerator = new JwtTokenGenerator(jwtOptions);
        return new AccountService(dbContext, passwordHasher, tokenGenerator);
    }

    private static RegisterRequest SampleRegisterRequest(string email = "jane@example.com") =>
        new(email, "correct-horse-battery-staple", "Jane Doe");

    [Fact]
    public async Task RegisterAsync_CreatesAUserAndReturnsAToken()
    {
        var service = NewService();

        var response = await service.RegisterAsync(SampleRegisterRequest());

        Assert.NotEmpty(response.AccessToken);
        Assert.Equal("jane@example.com", response.User.Email);
        Assert.Equal("Jane Doe", response.User.FullName);
    }

    [Fact]
    public async Task RegisterAsync_NormalizesEmailCasing()
    {
        var service = NewService();

        var response = await service.RegisterAsync(SampleRegisterRequest("Jane@Example.com"));

        Assert.Equal("jane@example.com", response.User.Email);
    }

    [Fact]
    public async Task RegisterAsync_WithADuplicateEmail_Throws()
    {
        var service = NewService();
        await service.RegisterAsync(SampleRegisterRequest());

        await Assert.ThrowsAsync<EmailAlreadyRegisteredException>(
            () => service.RegisterAsync(SampleRegisterRequest("JANE@example.com")));
    }

    [Fact]
    public async Task LoginAsync_WithCorrectCredentials_Succeeds()
    {
        var service = NewService();
        await service.RegisterAsync(SampleRegisterRequest());

        var response = await service.LoginAsync(new LoginRequest("jane@example.com", "correct-horse-battery-staple"));

        Assert.NotEmpty(response.AccessToken);
    }

    [Fact]
    public async Task LoginAsync_WithAWrongPassword_Throws()
    {
        var service = NewService();
        await service.RegisterAsync(SampleRegisterRequest());

        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => service.LoginAsync(new LoginRequest("jane@example.com", "wrong-password")));
    }

    [Fact]
    public async Task LoginAsync_WithAnUnknownEmail_ThrowsTheSameGenericError()
    {
        // Deliberately the same exception as a wrong password — an auth endpoint
        // should never reveal whether an email is registered.
        var service = NewService();

        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => service.LoginAsync(new LoginRequest("nobody@example.com", "whatever")));
    }

    [Fact]
    public async Task GetByIdAsync_ForARegisteredUser_ReturnsTheirProfile()
    {
        var service = NewService();
        var registered = await service.RegisterAsync(SampleRegisterRequest());

        var profile = await service.GetByIdAsync(registered.User.Id);

        Assert.NotNull(profile);
        Assert.Equal("Jane Doe", profile!.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ForAnUnknownId_ReturnsNull()
    {
        var service = NewService();

        var profile = await service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(profile);
    }
}
