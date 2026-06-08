using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkspace3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_AppWorkspaces_WorkspaceId",
                table: "AbpUsers");

            migrationBuilder.DropIndex(
                name: "IX_AbpUsers_WorkspaceId",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "AbpUsers");

            migrationBuilder.CreateTable(
                name: "AppWorkspaceUsers",
                columns: table => new
                {
                    UsersId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppWorkspaceUsers", x => new { x.UsersId, x.WorkspaceId });
                    table.ForeignKey(
                        name: "FK_AppWorkspaceUsers_AbpUsers_UsersId",
                        column: x => x.UsersId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppWorkspaceUsers_AppWorkspaces_WorkspaceId",
                        column: x => x.WorkspaceId,
                        principalTable: "AppWorkspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppWorkspaceUsers_WorkspaceId",
                table: "AppWorkspaceUsers",
                column: "WorkspaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppWorkspaceUsers");

            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "AbpUsers",
                type: "uuid",
                nullable: true);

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
        }
    }
}
