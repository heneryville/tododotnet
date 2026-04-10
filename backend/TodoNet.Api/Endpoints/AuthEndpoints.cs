using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TodoNet.Api.Dtos;
using TodoNet.Api.Exceptions;
using TodoNet.Api.Models;

namespace TodoNet.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", Register);
        group.MapPost("/login", Login);
        group.MapPost("/logout", Logout).RequireAuthorization();
        group.MapGet("/me", Me).RequireAuthorization();
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager)
    {
        var user = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = request.Email,
            Email = request.Email
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            throw new ValidationException(result.Errors.Select(e => e.Description).ToList());

        await signInManager.SignInAsync(user, isPersistent: false);
        return Results.Ok(new UserResponse(user.Id, user.Email!));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
            throw new UnauthorizedException();

        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, isPersistent: false, lockoutOnFailure: false);

        if (!result.Succeeded)
            throw new UnauthorizedException();

        return Results.Ok(new UserResponse(user.Id, user.Email!));
    }

    private static async Task<IResult> Logout(SignInManager<AppUser> signInManager)
    {
        await signInManager.SignOutAsync();
        return Results.Ok();
    }

    private static IResult Me(HttpContext ctx)
    {
        var id = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = ctx.User.FindFirstValue(ClaimTypes.Email);
        if (id is null || email is null) throw new UnauthorizedException();
        return Results.Ok(new UserResponse(id, email));
    }
}
