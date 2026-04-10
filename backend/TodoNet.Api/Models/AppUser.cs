using Microsoft.AspNetCore.Identity;

namespace TodoNet.Api.Models;

public class AppUser : IdentityUser
{
    // IdentityUser provides: Id (string GUID), UserName, NormalizedUserName,
    // Email, NormalizedEmail, PasswordHash, SecurityStamp
    // No additional fields needed for MVP
}
