using System.Globalization;
using System.Security.Claims;
using TodoNet.Api.Exceptions;

namespace TodoNet.Api.Binding;

public readonly struct RequestContext
{
    public string UserId { get; init; }
    public DateTimeOffset? IfUnmodifiedSince { get; init; }

    public static ValueTask<RequestContext> BindAsync(HttpContext ctx) =>
        ValueTask.FromResult(new RequestContext
        {
            UserId = ParseUserId(ctx),
            IfUnmodifiedSince = ParseIfUnmodifiedSince(ctx)
        });

    private static string ParseUserId(HttpContext ctx) =>
        ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException();

    private static DateTimeOffset? ParseIfUnmodifiedSince(HttpContext ctx)
    {
        if (ctx.Request.Headers.TryGetValue("If-Unmodified-Since", out var value)
            && DateTimeOffset.TryParseExact(value, "R",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var parsed))
        {
            // RFC 1123 has only second precision; treat as the latest moment in that second (which is equivalent to the next second)
            return parsed.AddSeconds(1);
        }
        return null;
    }
}
