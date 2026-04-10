using TodoNet.Api.Dtos;
using TodoNet.Api.Exceptions;

namespace TodoNet.Api.Middleware;

public class ErrorHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (ValidationException ex)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("Validation failed", ex.Errors));
        }
        catch (UnauthorizedException)
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("Unauthorized"));
        }
        catch (ForbiddenException)
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("Forbidden"));
        }
        catch (NotFoundException)
        {
            ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("Not found"));
        }
        catch (PreconditionFailedException)
        {
            ctx.Response.StatusCode = StatusCodes.Status412PreconditionFailed;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("That item has been modified since you last retrieved it. Check your changes and try again."));
        }
        catch (Exception)
        {
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new ErrorResponse("An unexpected error occurred"));
        }
    }
}

public static class ErrorHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ErrorHandlingMiddleware>();
}
