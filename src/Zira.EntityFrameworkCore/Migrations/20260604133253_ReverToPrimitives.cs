using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class ReverToPrimitives : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppProjects_AppWorkspaces_WorkspaceId",
                table: "AppProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTasks_AppWorkspaces_WorkspaceId",
                table: "AppTasks");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkspaceId",
                table: "AppTasks",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkspaceId",
                table: "AppProjects",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_AppProjects_AppWorkspaces_WorkspaceId",
                table: "AppProjects",
                column: "WorkspaceId",
                principalTable: "AppWorkspaces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppTasks_AppWorkspaces_WorkspaceId",
                table: "AppTasks",
                column: "WorkspaceId",
                principalTable: "AppWorkspaces",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppProjects_AppWorkspaces_WorkspaceId",
                table: "AppProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTasks_AppWorkspaces_WorkspaceId",
                table: "AppTasks");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkspaceId",
                table: "AppTasks",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkspaceId",
                table: "AppProjects",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AppProjects_AppWorkspaces_WorkspaceId",
                table: "AppProjects",
                column: "WorkspaceId",
                principalTable: "AppWorkspaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppTasks_AppWorkspaces_WorkspaceId",
                table: "AppTasks",
                column: "WorkspaceId",
                principalTable: "AppWorkspaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
