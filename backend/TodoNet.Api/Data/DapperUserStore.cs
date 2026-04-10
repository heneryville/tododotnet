using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using TodoNet.Api.Models;

namespace TodoNet.Api.Data;

public class DapperUserStore(IDbConnection db)
    : IUserStore<AppUser>,
      IUserPasswordStore<AppUser>,
      IUserEmailStore<AppUser>,
      IUserSecurityStampStore<AppUser>
{
    // ── IUserStore ──────────────────────────────────────────────────────────

    public async Task<IdentityResult> CreateAsync(AppUser user, CancellationToken ct)
    {
        await db.ExecuteAsync(
            """
            INSERT INTO Users (Id, UserName, NormalizedUserName, Email, NormalizedEmail, PasswordHash, SecurityStamp)
            VALUES (@Id, @UserName, @NormalizedUserName, @Email, @NormalizedEmail, @PasswordHash, @SecurityStamp)
            """, user);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateAsync(AppUser user, CancellationToken ct)
    {
        await db.ExecuteAsync(
            """
            UPDATE Users SET UserName=@UserName, NormalizedUserName=@NormalizedUserName,
            Email=@Email, NormalizedEmail=@NormalizedEmail,
            PasswordHash=@PasswordHash, SecurityStamp=@SecurityStamp
            WHERE Id=@Id
            """, user);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(AppUser user, CancellationToken ct)
    {
        await db.ExecuteAsync("DELETE FROM Users WHERE Id=@Id", new { user.Id });
        return IdentityResult.Success;
    }

    public async Task<AppUser?> FindByIdAsync(string userId, CancellationToken ct)
        => await db.QuerySingleOrDefaultAsync<AppUser>(
            "SELECT * FROM Users WHERE Id=@Id", new { Id = userId });

    public async Task<AppUser?> FindByNameAsync(string normalizedUserName, CancellationToken ct)
        => await db.QuerySingleOrDefaultAsync<AppUser>(
            "SELECT * FROM Users WHERE NormalizedUserName=@NormalizedUserName",
            new { NormalizedUserName = normalizedUserName });

    public Task<string> GetUserIdAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.Id);

    public Task<string?> GetUserNameAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.UserName);

    public Task SetUserNameAsync(AppUser user, string? userName, CancellationToken ct)
    {
        user.UserName = userName;
        return Task.CompletedTask;
    }

    public Task<string?> GetNormalizedUserNameAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.NormalizedUserName);

    public Task SetNormalizedUserNameAsync(AppUser user, string? normalizedName, CancellationToken ct)
    {
        user.NormalizedUserName = normalizedName;
        return Task.CompletedTask;
    }

    // ── IUserPasswordStore ──────────────────────────────────────────────────

    public Task SetPasswordHashAsync(AppUser user, string? passwordHash, CancellationToken ct)
    {
        user.PasswordHash = passwordHash;
        return Task.CompletedTask;
    }

    public Task<string?> GetPasswordHashAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.PasswordHash);

    public Task<bool> HasPasswordAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.PasswordHash is not null);

    // ── IUserEmailStore ─────────────────────────────────────────────────────

    public Task SetEmailAsync(AppUser user, string? email, CancellationToken ct)
    {
        user.Email = email;
        return Task.CompletedTask;
    }

    public Task<string?> GetEmailAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.Email);

    public Task<bool> GetEmailConfirmedAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(true); // No email verification for MVP

    public Task SetEmailConfirmedAsync(AppUser user, bool confirmed, CancellationToken ct)
        => Task.CompletedTask;

    public async Task<AppUser?> FindByEmailAsync(string normalizedEmail, CancellationToken ct)
        => await db.QuerySingleOrDefaultAsync<AppUser>(
            "SELECT * FROM Users WHERE NormalizedEmail=@NormalizedEmail",
            new { NormalizedEmail = normalizedEmail });

    public Task<string?> GetNormalizedEmailAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.NormalizedEmail);

    public Task SetNormalizedEmailAsync(AppUser user, string? normalizedEmail, CancellationToken ct)
    {
        user.NormalizedEmail = normalizedEmail;
        return Task.CompletedTask;
    }

    // ── IUserSecurityStampStore ─────────────────────────────────────────────

    public Task SetSecurityStampAsync(AppUser user, string stamp, CancellationToken ct)
    {
        user.SecurityStamp = stamp;
        return Task.CompletedTask;
    }

    public Task<string?> GetSecurityStampAsync(AppUser user, CancellationToken ct)
        => Task.FromResult(user.SecurityStamp);

    // ── IDisposable ─────────────────────────────────────────────────────────

    public void Dispose() { }
}
