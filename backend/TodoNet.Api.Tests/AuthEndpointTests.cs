using System.Net;
using System.Net.Http.Json;
using TodoNet.Api.Dtos;

namespace TodoNet.Api.Tests;

public class AuthEndpointTests(TodoApiFactory factory)
    : IClassFixture<TodoApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient(
        new() { HandleCookies = true, AllowAutoRedirect = false });

    [Fact]
    public async Task Register_WithValidCredentials_Returns200WithUser()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "register-test@example.com",
            password = "password123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(body);
        Assert.Equal("register-test@example.com", body.Email);
        Assert.NotEmpty(body.Id);
    }

    [Fact]
    public async Task Register_WithShortPassword_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "short-pw@example.com",
            password = "abc"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "login-fail@example.com",
            password = "password123"
        });

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "login-fail@example.com",
            password = "wrongpassword"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithoutAuth_Returns401()
    {
        var unauthClient = factory.CreateClient(new() { AllowAutoRedirect = false });
        var response = await unauthClient.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
