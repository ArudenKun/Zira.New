using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zira.Migrations
{
    /// <inheritdoc />
    public partial class AddedWorkspaceIdToIdentityUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WorkspaceId",
                table: "AbpUsers",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkspaceId",
                table: "AbpUsers");
        }
    }
}
