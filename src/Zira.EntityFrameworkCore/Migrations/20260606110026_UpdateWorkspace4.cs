using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkspace4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "AppWorkspaces");

            migrationBuilder.AddColumn<Guid>(
                name: "IconId",
                table: "AppWorkspaces",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppTasks_CreatorId",
                table: "AppTasks",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppTasks_DeleterId",
                table: "AppTasks",
                column: "DeleterId");

            migrationBuilder.CreateIndex(
                name: "IX_AppTasks_LastModifierId",
                table: "AppTasks",
                column: "LastModifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppTasks_AbpUsers_CreatorId",
                table: "AppTasks",
                column: "CreatorId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppTasks_AbpUsers_DeleterId",
                table: "AppTasks",
                column: "DeleterId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppTasks_AbpUsers_LastModifierId",
                table: "AppTasks",
                column: "LastModifierId",
                principalTable: "AbpUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppTasks_AbpUsers_CreatorId",
                table: "AppTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTasks_AbpUsers_DeleterId",
                table: "AppTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_AppTasks_AbpUsers_LastModifierId",
                table: "AppTasks");

            migrationBuilder.DropIndex(
                name: "IX_AppTasks_CreatorId",
                table: "AppTasks");

            migrationBuilder.DropIndex(
                name: "IX_AppTasks_DeleterId",
                table: "AppTasks");

            migrationBuilder.DropIndex(
                name: "IX_AppTasks_LastModifierId",
                table: "AppTasks");

            migrationBuilder.DropColumn(
                name: "IconId",
                table: "AppWorkspaces");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "AppWorkspaces",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
