using TodoNet.Api.Binding;
using TodoNet.Api.Dtos;
using TodoNet.Api.Services;

namespace TodoNet.Api.Endpoints;

public static class ItemEndpoints
{
    public static void MapItemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/todos").RequireAuthorization();

        group.MapGet("/", GetAll);
        group.MapPost("/", Create);
        group.MapPatch("/{id:int}", Update);
        group.MapDelete("/{id:int}", Delete);
    }

    private static async Task<IResult> GetAll(
        RequestContext ctx, TodoItemService service)
    {
        var items = await service.GetAllAsync(ctx);
        return Results.Ok(items);
    }

    private static async Task<IResult> Create(
        CreateTodoRequest request, RequestContext ctx, TodoItemService service)
    {
        var item = await service.CreateAsync(ctx, request);
        return Results.Created($"/api/todos/{item.Id}", item);
    }

    private static async Task<IResult> Update(
        int id, UpdateTodoRequest request, RequestContext ctx, TodoItemService service)
    {
        var item = await service.UpdateAsync(ctx, id, request);
        return Results.Ok(item);
    }

    private static async Task<IResult> Delete(
        int id, RequestContext ctx, TodoItemService service)
    {
        await service.DeleteAsync(ctx, id);
        return Results.NoContent();
    }
}
