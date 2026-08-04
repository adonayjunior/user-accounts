namespace UserAccounts.Api.Services;

public abstract class AccountException(string message) : Exception(message);

public sealed class EmailAlreadyRegisteredException(string email)
    : AccountException($"An account with email '{email}' already exists.");

public sealed class InvalidCredentialsException()
    : AccountException("Invalid email or password.");
