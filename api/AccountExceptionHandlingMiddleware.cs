using Microsoft.AspNetCore.Mvc;
using UserAccounts.Api.Services;

namespace UserAccounts.Api;

public sealed class AccountExceptionHandlingMiddleware(RequestDelegate next, ILogger<AccountExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (InvalidCredentialsException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, "Invalid credentials", ex.Message);
        }
        catch (AccountException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Invalid account operation", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "Unexpected error", "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        var problem = new ProblemDetails { Status = statusCode, Title = title, Detail = detail };
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}
