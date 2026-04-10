using FluentMigrator;

namespace TodoNet.Api.Migrations;

[Migration(1)]
public class M001_CreateUsersTable : Migration
{
    public override void Up()
    {
        Create.Table("Users")
            .WithColumn("Id").AsString().PrimaryKey()
            .WithColumn("UserName").AsString().Unique().NotNullable()
            .WithColumn("NormalizedUserName").AsString().Unique().NotNullable()
            .WithColumn("Email").AsString().Unique().NotNullable()
            .WithColumn("NormalizedEmail").AsString().Unique().NotNullable()
            .WithColumn("PasswordHash").AsString().Nullable()
            .WithColumn("SecurityStamp").AsString().Nullable();
    }

    public override void Down()
    {
        Delete.Table("Users");
    }
}
