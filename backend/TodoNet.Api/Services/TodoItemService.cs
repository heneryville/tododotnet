using TodoNet.Api.Binding;
using TodoNet.Api.Data;
using TodoNet.Api.Dtos;
using TodoNet.Api.Exceptions;
using TodoNet.Api.Models;

namespace TodoNet.Api.Services;

public class TodoItemService(TodoRepository repo)
{
    public async Task<IEnumerable<TodoItemResponse>> GetAllAsync(RequestContext ctx)
    {
        var items = await repo.GetByUserIdAsync(ctx.UserId);
        return items.Select(ToResponse);
    }

    public async Task<TodoItemResponse> CreateAsync(RequestContext ctx, CreateTodoRequest request)
    {
        Validate(request.Content);

        if (await repo.CountByUserIdAsync(ctx.UserId) >= 100)
            throw new ValidationException("You can have at most 100 items.");

        var item = new TodoItem
        {
            UserId = ctx.UserId,
            Content = request.Content.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        item.Id = await repo.CreateAsync(item);
        return ToResponse(item);
    }

    public async Task<TodoItemResponse> UpdateAsync(RequestContext ctx, int id, UpdateTodoRequest request)
    {
        var item = await repo.FindByIdAsync(id) ?? throw new NotFoundException();
        if (item.UserId != ctx.UserId) throw new ForbiddenException();

        if (request.Content is not null)
        {
            Validate(request.Content);
            item.Content = request.Content.Trim();
        }

        if (request.IsCompleted is not null)
            item.IsCompleted = request.IsCompleted.Value;

        item.UpdatedAt = DateTime.UtcNow;
        if (!await repo.UpdateAsync(item, ctx.IfUnmodifiedSince))
            throw new PreconditionFailedException();
        return ToResponse(item);
    }

    public async Task DeleteAsync(RequestContext ctx, int id)
    {
        var item = await repo.FindByIdAsync(id) ?? throw new NotFoundException();
        if (item.UserId != ctx.UserId) throw new ForbiddenException();
        if (!await repo.DeleteAsync(id, ctx.UserId, ctx.IfUnmodifiedSince))
            throw new PreconditionFailedException();
    }

    private static void Validate(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ValidationException("Content is required.");
        if (content.Length > 1000)
            throw new ValidationException("Content must be 1000 characters or fewer.");
    }

    private static TodoItemResponse ToResponse(TodoItem item)
        => new(item.Id, item.Content, item.IsCompleted, item.CreatedAt, item.UpdatedAt);
}
