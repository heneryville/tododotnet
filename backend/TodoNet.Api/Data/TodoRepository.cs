using System.Data;
using Dapper;
using TodoNet.Api.Models;

namespace TodoNet.Api.Data;

public class TodoRepository(IDbConnection db)
{
    public async Task<IEnumerable<TodoItem>> GetByUserIdAsync(string userId)
        => await db.QueryAsync<TodoItem>(
            "SELECT * FROM TodoItems WHERE UserId=@UserId ORDER BY CreatedAt",
            new { UserId = userId });

    public async Task<TodoItem?> FindByIdAsync(int id)
        => await db.QuerySingleOrDefaultAsync<TodoItem>(
            "SELECT * FROM TodoItems WHERE Id=@Id", new { Id = id });

    public async Task<int> CountByUserIdAsync(string userId)
        => await db.QuerySingleAsync<int>(
            "SELECT COUNT(*) FROM TodoItems WHERE UserId=@UserId",
            new { UserId = userId });

    public async Task<int> CreateAsync(TodoItem item)
        => await db.QuerySingleAsync<int>(
            """
            INSERT INTO TodoItems (UserId, Content, IsCompleted, CreatedAt, UpdatedAt)
            VALUES (@UserId, @Content, @IsCompleted, @CreatedAt, @UpdatedAt);
            SELECT last_insert_rowid();
            """, item);

    public async Task<bool> UpdateAsync(TodoItem item, DateTimeOffset? ifUnmodifiedSince = null)
    {
        var rowsAffected = await db.ExecuteAsync(
            """
            UPDATE TodoItems
            SET Content=@Content, IsCompleted=@IsCompleted, UpdatedAt=@UpdatedAt
            WHERE Id=@Id AND UserId=@UserId
              AND (@IfUnmodifiedSince IS NULL OR UpdatedAt <= @IfUnmodifiedSince)
            """,
            new
            {
                item.Content,
                item.IsCompleted,
                item.UpdatedAt,
                item.Id,
                item.UserId,
                IfUnmodifiedSince = ifUnmodifiedSince?.UtcDateTime
            });

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id, string userId, DateTimeOffset? ifUnmodifiedSince = null)
    {
        var rowsAffected = await db.ExecuteAsync(
            """
            DELETE FROM TodoItems
            WHERE Id=@Id AND UserId=@UserId
              AND (@IfUnmodifiedSince IS NULL OR UpdatedAt <= @IfUnmodifiedSince)
            """,
            new { Id = id, UserId = userId, IfUnmodifiedSince = ifUnmodifiedSince?.UtcDateTime });

        return rowsAffected > 0;
    }
}
