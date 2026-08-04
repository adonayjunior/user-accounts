using System.ComponentModel.DataAnnotations;

namespace UserAccounts.Api.Models;

public sealed record RegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password,
    [Required, MinLength(1)] string FullName);

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record UserDto(Guid Id, string Email, string FullName, DateTimeOffset CreatedAtUtc)
{
    public static UserDto From(User user) => new(user.Id, user.Email, user.FullName, user.CreatedAtUtc);
}

public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAtUtc, UserDto User);
