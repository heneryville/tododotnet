using FluentMigrator;

namespace TodoNet.Api.Migrations;

[Migration(2)]
public class M002_CreateTodoItemsTable : Migration
{
    public override void Up()
    {
        Create.Table("TodoItems")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()
            .WithColumn("UserId").AsString().NotNullable()
                .ForeignKey("FK_TodoItems_Users", "Users", "Id")
            .WithColumn("Content").AsString(1000).NotNullable()
            .WithColumn("IsCompleted").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("UpdatedAt").AsDateTime().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("TodoItems");
    }
}
