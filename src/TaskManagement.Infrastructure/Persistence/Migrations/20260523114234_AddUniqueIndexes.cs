using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddUniqueIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Tasks_Title_ProjectId_Unique",
            table: "Tasks",
            columns: new[] { "Title", "ProjectId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Projects_Name_Unique",
            table: "Projects",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Tasks_Title_ProjectId_Unique",
            table: "Tasks");

        migrationBuilder.DropIndex(
            name: "IX_Projects_Name_Unique",
            table: "Projects");
    }
}
