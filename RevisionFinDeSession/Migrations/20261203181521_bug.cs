using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevisionFinDeSession.Migrations
{
    /// <inheritdoc />
    public partial class bug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_projectId",
                table: "MyTasks");

            migrationBuilder.RenameColumn(
                name: "projectId",
                table: "MyTasks",
                newName: "ProjectId");

            migrationBuilder.RenameIndex(
                name: "IX_MyTasks_projectId",
                table: "MyTasks",
                newName: "IX_MyTasks_ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "MyTasks",
                newName: "projectId");

            migrationBuilder.RenameIndex(
                name: "IX_MyTasks_ProjectId",
                table: "MyTasks",
                newName: "IX_MyTasks_projectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_projectId",
                table: "MyTasks",
                column: "projectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
