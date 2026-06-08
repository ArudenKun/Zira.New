using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_UserId",
                table: "AppWorkspaces");

            migrationBuilder.DropIndex(
                name: "IX_AppWorkspaces_UserId",
                table: "AppWorkspaces");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "AppWorkspaces");

            migrationBuilder.CreateIndex(
                name: "IX_AppWorkspaces_CreatorId",
                table: "AppWorkspaces",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AppWorkspaces_DeleterId",
                table: "AppWorkspaces",
                column: "DeleterId");

            migrationBuilder.CreateIndex(
                name: "IX_AppWorkspaces_LastModifierId",
                table: "AppWorkspaces",
                column: "LastModifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_CreatorId",
                table: "AppWorkspaces",
                column: "CreatorId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_DeleterId",
                table: "AppWorkspaces",
                column: "DeleterId",
                principalTable: "AbpUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_LastModifierId",
                table: "AppWorkspaces",
                column: "LastModifierId",
                principalTable: "AbpUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_CreatorId",
                table: "AppWorkspaces");

            migrationBuilder.DropForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_DeleterId",
                table: "AppWorkspaces");

            migrationBuilder.DropForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_LastModifierId",
                table: "AppWorkspaces");

            migrationBuilder.DropIndex(
                name: "IX_AppWorkspaces_CreatorId",
                table: "AppWorkspaces");

            migrationBuilder.DropIndex(
                name: "IX_AppWorkspaces_DeleterId",
                table: "AppWorkspaces");

            migrationBuilder.DropIndex(
                name: "IX_AppWorkspaces_LastModifierId",
                table: "AppWorkspaces");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "AppWorkspaces",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_AppWorkspaces_UserId",
                table: "AppWorkspaces",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AppWorkspaces_AbpUsers_UserId",
                table: "AppWorkspaces",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
