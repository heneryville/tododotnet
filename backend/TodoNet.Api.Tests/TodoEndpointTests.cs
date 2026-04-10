using System.Net;
using System.Net.Http.Json;
using TodoNet.Api.Dtos;

namespace TodoNet.Api.Tests;

public class TodoEndpointTests : IClassFixture<TodoApiFactory>
{
    private readonly TodoApiFactory _factory;

    public TodoEndpointTests(TodoApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string email)
    {
        var client = _factory.CreateClient(
            new() { HandleCookies = true, AllowAutoRedirect = false });

        await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password = "password123"
        });

        return client;
    }

    [Fact]
    public async Task GetTodos_WhenAuthenticated_ReturnsEmptyList()
    {
        var client = await CreateAuthenticatedClientAsync("get-todos@example.com");

        var response = await client.GetAsync("/api/todos/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var todos = await response.Content.ReadFromJsonAsync<List<TodoItemResponse>>();
        Assert.NotNull(todos);
        Assert.Empty(todos);
    }

    [Fact]
    public async Task CreateTodo_WithValidContent_Returns201()
    {
        var client = await CreateAuthenticatedClientAsync("create-todo@example.com");

        var response = await client.PostAsJsonAsync("/api/todos/", new { content = "Buy milk" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var item = await response.Content.ReadFromJsonAsync<TodoItemResponse>();
        Assert.NotNull(item);
        Assert.Equal("Buy milk", item.Content);
        Assert.False(item.IsCompleted);
    }

    [Fact]
    public async Task CreateTodo_WithEmptyContent_Returns400()
    {
        var client = await CreateAuthenticatedClientAsync("empty-todo@example.com");

        var response = await client.PostAsJsonAsync("/api/todos/", new { content = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteTodo_OwnedByAnotherUser_Returns403()
    {
        var client1 = await CreateAuthenticatedClientAsync("owner@example.com");
        var client2 = await CreateAuthenticatedClientAsync("other@example.com");

        // User 1 creates a todo
        var createResponse = await client1.PostAsJsonAsync("/api/todos/", new { content = "User 1's todo" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoItemResponse>();

        // User 2 tries to delete it
        var deleteResponse = await client2.DeleteAsync($"/api/todos/{created!.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateTodo_WithStaleIfUnmodifiedSince_Returns412()
    {
        var client = await CreateAuthenticatedClientAsync("precondition-update@example.com");

        var createResponse = await client.PostAsJsonAsync("/api/todos/", new { content = "Original" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoItemResponse>();

        var req1 = new HttpRequestMessage(HttpMethod.Patch, $"/api/todos/{created!.Id}");
        req1.Content = JsonContent.Create(new { content = "Updated" });
        await client.SendAsync(req1);

        var staleDate = created.UpdatedAt.AddSeconds(-1).ToString("R");
        var req2 = new HttpRequestMessage(HttpMethod.Patch, $"/api/todos/{created.Id}");
        req2.Content = JsonContent.Create(new { content = "Conflict" });
        req2.Headers.TryAddWithoutValidation("If-Unmodified-Since", staleDate);

        var response = await client.SendAsync(req2);
        Assert.Equal(HttpStatusCode.PreconditionFailed, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(body);
        Assert.Equal("That item has been modified since you last retrieved it. Check your changes and try again.", body.Error);
    }

    [Fact]
    public async Task DeleteTodo_WithStaleIfUnmodifiedSince_Returns412()
    {
        var client = await CreateAuthenticatedClientAsync("precondition-delete@example.com");

        var createResponse = await client.PostAsJsonAsync("/api/todos/", new { content = "To delete" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoItemResponse>();

        var req1 = new HttpRequestMessage(HttpMethod.Patch, $"/api/todos/{created!.Id}");
        req1.Content = JsonContent.Create(new { content = "Updated" });
        await client.SendAsync(req1);

        var staleDate = created.UpdatedAt.AddSeconds(-1).ToString("R");
        var req2 = new HttpRequestMessage(HttpMethod.Delete, $"/api/todos/{created.Id}");
        req2.Headers.TryAddWithoutValidation("If-Unmodified-Since", staleDate);

        var response = await client.SendAsync(req2);
        Assert.Equal(HttpStatusCode.PreconditionFailed, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(body);
        Assert.Equal("That item has been modified since you last retrieved it. Check your changes and try again.", body.Error);
    }
}
