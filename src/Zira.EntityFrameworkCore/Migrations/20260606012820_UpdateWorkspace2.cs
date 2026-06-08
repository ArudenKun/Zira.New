using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkspace2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AppProjects_CreatorId",
                table: "AppProjects",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppProjects_DeleterId",
                table: "AppProjects",
                column: "DeleterId");

            migrationBuilder.CreateIndex(
                name: "IX_AppProjects_LastModifierId",
                table: "AppProjects",
                column: "LastModifierId");

            migrationBuilder.CreateIndex(
                name: "IX_AbpUsers_WorkspaceId",
                table: "AbpUsers",
                column: "WorkspaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_AppWorkspaces_WorkspaceId",
                table: "AbpUsers",
                column: "WorkspaceId",
                principalTable: "AppWorkspaces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppProjects_AbpUsers_CreatorId",
                table: "AppProjects",
                column: "CreatorId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppProjects_AbpUsers_DeleterId",
                table: "AppProjects",
                column: "DeleterId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppProjects_AbpUsers_LastModifierId",
                table: "AppProjects",
                column: "LastModifierId",
                principalTable: "AbpUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_AppWorkspaces_WorkspaceId",
                table: "AbpUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AppProjects_AbpUsers_CreatorId",
                table: "AppProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_AppProjects_AbpUsers_DeleterId",
                table: "AppProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_AppProjects_AbpUsers_LastModifierId",
                table: "AppProjects");

            migrationBuilder.DropIndex(
                name: "IX_AppProjects_CreatorId",
                table: "AppProjects");

            migrationBuilder.DropIndex(
                name: "IX_AppProjects_DeleterId",
                table: "AppProjects");

            migrationBuilder.DropIndex(
                name: "IX_AppProjects_LastModifierId",
                table: "AppProjects");

            migrationBuilder.DropIndex(
                name: "IX_AbpUsers_WorkspaceId",
                table: "AbpUsers");
        }
    }
}
