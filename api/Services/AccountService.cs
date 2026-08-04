using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserAccounts.Api.Data;
using UserAccounts.Api.Models;

namespace UserAccounts.Api.Services;

public interface IAccountService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}

public sealed class AccountService(
    AccountsDbContext dbContext,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenGenerator tokenGenerator) : IAccountService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var alreadyExists = await dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, ct);
        if (alreadyExists)
            throw new EmailAlreadyRegisteredException(normalizedEmail);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            FullName = request.FullName.Trim(),
            PasswordHash = string.Empty,
            CreatedAtUtc = DateTimeOffset.UtcNow,
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(ct);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct)
                   ?? throw new InvalidCredentialsException();

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new InvalidCredentialsException();

        return BuildAuthResponse(user);
    }

    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await dbContext.Users.FindAsync([id], ct);
        return user is null ? null : UserDto.From(user);
    }

    private AuthResponse BuildAuthResponse(User user)
    {
        var (token, expiresAtUtc) = tokenGenerator.GenerateFor(user);
        return new AuthResponse(token, expiresAtUtc, UserDto.From(user));
    }
}
