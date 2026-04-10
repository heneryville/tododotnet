namespace TodoNet.Api.Dtos;

public record CreateTodoRequest(string Content);
public record UpdateTodoRequest(string? Content, bool? IsCompleted);
public record TodoItemResponse(int Id, string Content, bool IsCompleted, DateTime CreatedAt, DateTime UpdatedAt);
