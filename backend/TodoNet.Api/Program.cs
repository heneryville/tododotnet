using System.Data;
using Dapper;
using FluentMigrator.Runner;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using TodoNet.Api.Data;
using TodoNet.Api.Endpoints;
using TodoNet.Api.Migrations;
using TodoNet.Api.Middleware;
using TodoNet.Api.Models;
using TodoNet.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Dapper reads DateTime from SQLite as Unspecified kind; restore Utc so the JSON
// serializer appends "Z" and the browser doesn't misinterpret the value as local time.
SqlMapper.AddTypeHandler(new UtcDateTimeHandler());

// Database connection (scoped = one connection per request)
// Read connection string lazily so test overrides via IConfiguration are picked up
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var conn = new SqliteConnection(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection"));
    conn.Open();
    return conn;
});

// FluentMigrator
builder.Services.AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddSQLite()
        .WithGlobalConnectionString(sp =>
        {
            return sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection");
        })
        .ScanIn(typeof(M001_CreateUsersTable).Assembly).For.Migrations())
    .AddLogging(lb => lb.AddFluentMigratorConsole());

// ASP.NET Core Identity (no roles, custom Dapper store)
builder.Services.AddIdentityCore<AppUser>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 7;
})
.AddUserStore<DapperUserStore>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    // Always in production; None allows HTTP in local dev/tests
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.None
        : CookieSecurePolicy.Always;
    // Return 401/403 JSON instead of redirect to login page
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();

// App services
builder.Services.AddScoped<TodoRepository>();
builder.Services.AddScoped<TodoItemService>();

// CORS — allow any origin (local dev only)
// AllowAnyOrigin() can't combine with AllowCredentials(), so use SetIsOriginAllowed instead
builder.Services.AddCors(options =>
{
    options.AddPolicy("SPA-API", policy =>
        policy.SetIsOriginAllowed(_ => true)
              .AllowCredentials()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "TodoNet API", Version = "v1" });
});

var app = builder.Build();

// Run migrations on startup
using (var scope = app.Services.CreateScope())
{
    var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
    runner.MigrateUp();
}

app.UseCors("SPA-API");
app.UseErrorHandling();

// Security headers — no HSTS since the app runs over HTTP locally
app.Use((ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";          // block MIME sniffing
    h["X-Frame-Options"] = "DENY";                    // prevent clickjacking
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["X-Permitted-Cross-Domain-Policies"] = "none";  // block Flash/PDF cross-domain reads
    h["Cache-Control"] = "no-store";                  // don't cache API responses
    // Swagger UI needs scripts, styles, and images — relax CSP for those paths
    var isSwagger = ctx.Request.Path.StartsWithSegments("/swagger");
    h["Content-Security-Policy"] = isSwagger
        ? "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:"
        : "default-src 'none'";
    return next();
});

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAuthEndpoints();
app.MapItemEndpoints();

app.Run();

public partial class Program { }
